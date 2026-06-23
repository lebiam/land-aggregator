using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace LandAggregator.IntegrationTests;

[Collection(PostgisCollection.Name)]
public sealed class ApiEndpointsTests
{
    private readonly HttpClient _client;

    public ApiEndpointsTests(PostgisApiFixture fixture) => _client = fixture.Client;

    [Fact]
    public async Task Health_ReturnsHealthy()
    {
        var response = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetParcels_ReturnsFeatureCollection_WithSeededParcels()
    {
        using var doc = await GetJsonAsync("/api/parcels");
        var root = doc.RootElement;

        Assert.Equal("FeatureCollection", root.GetProperty("type").GetString());
        Assert.True(root.GetProperty("features").GetArrayLength() >= 10);
    }

    [Fact]
    public async Task GetParcels_WithBbox_ReturnsSubset()
    {
        using var all = await GetJsonAsync("/api/parcels");
        var total = all.RootElement.GetProperty("features").GetArrayLength();

        // A tiny bbox around the grid origin excludes the isolated parcels.
        using var filtered = await GetJsonAsync("/api/parcels?bbox=1.3590,43.4995,1.3625,43.5015");
        var subset = filtered.RootElement.GetProperty("features").GetArrayLength();

        Assert.True(subset > 0);
        Assert.True(subset <= total);
    }

    [Fact]
    public async Task CreateLandUnit_TwoAdjacentParcels_PersistsUnionAndArea()
    {
        var ids = await GetParcelIdsByReferenceAsync();

        var response = await _client.PostAsJsonAsync("/api/land-units", new
        {
            name = "Assiette deux parcelles",
            parcelIds = new[] { ids["DEMO-0001"], ids["DEMO-0002"] }
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(2, doc.RootElement.GetProperty("parcelCount").GetInt32());
        Assert.True(doc.RootElement.GetProperty("totalAreaSquareMeters").GetDecimal() > 0);
    }

    [Fact]
    public async Task CreateLandUnit_SingleParcel_IsAllowed()
    {
        var ids = await GetParcelIdsByReferenceAsync();
        var response = await _client.PostAsJsonAsync("/api/land-units", new
        {
            name = "Assiette mono",
            parcelIds = new[] { ids["DEMO-0005"] }
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateLandUnit_NonContiguous_Returns422_WithBreakingParcels()
    {
        var ids = await GetParcelIdsByReferenceAsync();

        var response = await _client.PostAsJsonAsync("/api/land-units", new
        {
            name = "Assiette KO",
            parcelIds = new[] { ids["DEMO-0001"], ids["DEMO-0010"] } // grid + isolated
        });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(doc.RootElement.TryGetProperty("breakingParcelIds", out var breaking));
        Assert.True(breaking.GetArrayLength() >= 1);
    }

    [Fact]
    public async Task FullFlow_Score_Feasibility_Note_AreComputedAndPersisted()
    {
        var ids = await GetParcelIdsByReferenceAsync();
        var create = await _client.PostAsJsonAsync("/api/land-units", new
        {
            name = "Assiette analyse",
            parcelIds = new[] { ids["DEMO-0001"], ids["DEMO-0002"], ids["DEMO-0003"] }
        });
        create.EnsureSuccessStatusCode();
        using var created = JsonDocument.Parse(await create.Content.ReadAsStringAsync());
        var landUnitId = created.RootElement.GetProperty("id").GetGuid();

        var score = await _client.PostAsync($"/api/land-units/{landUnitId}/score", null);
        Assert.Equal(HttpStatusCode.Created, score.StatusCode);
        using var scoreDoc = JsonDocument.Parse(await score.Content.ReadAsStringAsync());
        Assert.InRange(scoreDoc.RootElement.GetProperty("globalScore").GetDecimal(), 0m, 100m);

        var feasibility = await _client.PostAsync($"/api/land-units/{landUnitId}/feasibility", null);
        Assert.Equal(HttpStatusCode.Created, feasibility.StatusCode);

        var note = await _client.PostAsync($"/api/land-units/{landUnitId}/opportunity-note", null);
        Assert.Equal(HttpStatusCode.Created, note.StatusCode);
        using var noteDoc = JsonDocument.Parse(await note.Content.ReadAsStringAsync());
        Assert.False(string.IsNullOrWhiteSpace(noteDoc.RootElement.GetProperty("recommendation").GetString()));

        // Latest endpoints return the persisted results.
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync($"/api/land-units/{landUnitId}/scores/latest")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync($"/api/land-units/{landUnitId}/feasibility/latest")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync($"/api/land-units/{landUnitId}/opportunity-note/latest")).StatusCode);
    }

    [Fact]
    public async Task GetParcelNeighbors_ReturnsAdjacencyForGridParcel()
    {
        var ids = await GetParcelIdsByReferenceAsync();
        using var doc = await GetJsonAsync($"/api/parcels/{ids["DEMO-0001"]}/neighbors");
        Assert.True(doc.RootElement.GetArrayLength() >= 1);
    }

    private async Task<JsonDocument> GetJsonAsync(string url)
    {
        var response = await _client.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync());
    }

    private async Task<Dictionary<string, Guid>> GetParcelIdsByReferenceAsync()
    {
        using var doc = await GetJsonAsync("/api/parcels");
        var map = new Dictionary<string, Guid>();
        foreach (var feature in doc.RootElement.GetProperty("features").EnumerateArray())
        {
            var props = feature.GetProperty("properties");
            var reference = props.GetProperty("cadastralReference").GetString()!;
            map[reference] = Guid.Parse(props.GetProperty("id").GetString()!);
        }
        return map;
    }
}

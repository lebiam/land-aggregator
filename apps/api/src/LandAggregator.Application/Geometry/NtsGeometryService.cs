using LandAggregator.Domain.Common;
using NetTopologySuite;
using NetTopologySuite.Geometries;
using ProjNet.CoordinateSystems;
using ProjNet.CoordinateSystems.Transformations;

namespace LandAggregator.Application.Geometry;

/// <summary>
/// NetTopologySuite + ProjNet implementation of <see cref="IGeometryService"/>.
/// Pure (no I/O), so the LandUnit creation pipeline is fully unit-testable.
/// </summary>
public sealed class NtsGeometryService : IGeometryService
{
    /// <summary>Tolerance (meters) used to heal tiny gaps when assessing contiguity.</summary>
    public const double ContiguityToleranceMeters = 0.5d;

    private const string Wkt2154 =
        "PROJCS[\"RGF93 / Lambert-93\",GEOGCS[\"RGF93\",DATUM[\"Reseau_Geodesique_Francais_1993\"," +
        "SPHEROID[\"GRS 1980\",6378137,298.257222101,AUTHORITY[\"EPSG\",\"7019\"]]," +
        "TOWGS84[0,0,0,0,0,0,0],AUTHORITY[\"EPSG\",\"6171\"]],PRIMEM[\"Greenwich\",0," +
        "AUTHORITY[\"EPSG\",\"8901\"]],UNIT[\"degree\",0.0174532925199433," +
        "AUTHORITY[\"EPSG\",\"9122\"]],AUTHORITY[\"EPSG\",\"4171\"]]," +
        "PROJECTION[\"Lambert_Conformal_Conic_2SP\"],PARAMETER[\"standard_parallel_1\",49]," +
        "PARAMETER[\"standard_parallel_2\",44],PARAMETER[\"latitude_of_origin\",46.5]," +
        "PARAMETER[\"central_meridian\",3],PARAMETER[\"false_easting\",700000]," +
        "PARAMETER[\"false_northing\",6600000],UNIT[\"metre\",1,AUTHORITY[\"EPSG\",\"9001\"]]," +
        "AXIS[\"X\",EAST],AXIS[\"Y\",NORTH],AUTHORITY[\"EPSG\",\"2154\"]]";

    private const string Wkt4326 =
        "GEOGCS[\"WGS 84\",DATUM[\"WGS_1984\",SPHEROID[\"WGS 84\",6378137,298.257223563," +
        "AUTHORITY[\"EPSG\",\"7030\"]],AUTHORITY[\"EPSG\",\"6326\"]],PRIMEM[\"Greenwich\",0," +
        "AUTHORITY[\"EPSG\",\"8901\"]],UNIT[\"degree\",0.0174532925199433," +
        "AUTHORITY[\"EPSG\",\"9122\"]],AUTHORITY[\"EPSG\",\"4326\"]]";

    private readonly GeometryFactory _factory2154 =
        NtsGeometryServices.Instance.CreateGeometryFactory(Crs.Lambert93);
    private readonly GeometryFactory _factory4326 =
        NtsGeometryServices.Instance.CreateGeometryFactory(Crs.Wgs84);

    private readonly MathTransform _to2154;
    private readonly MathTransform _to4326;

    public NtsGeometryService()
    {
        var csFactory = new CoordinateSystemFactory();
        var lambert = csFactory.CreateFromWkt(Wkt2154);
        var wgs = csFactory.CreateFromWkt(Wkt4326);
        var ctFactory = new CoordinateTransformationFactory();
        _to2154 = ctFactory.CreateFromCoordinateSystems(wgs, lambert).MathTransform;
        _to4326 = ctFactory.CreateFromCoordinateSystems(lambert, wgs).MathTransform;
    }

    public MultiPolygon ToLambert93(NetTopologySuite.Geometries.Geometry wgs84)
        => AsMultiPolygon(Transform(wgs84, _to2154, _factory2154), _factory2154);

    public NetTopologySuite.Geometries.Geometry ToWgs84(NetTopologySuite.Geometries.Geometry lambert93)
        => Transform(lambert93, _to4326, _factory4326);

    public decimal AreaSquareMeters(NetTopologySuite.Geometries.Geometry lambert93)
        => Math.Round((decimal)lambert93.Area, 2, MidpointRounding.AwayFromZero);

    public MultiPolygon Union(IReadOnlyCollection<NetTopologySuite.Geometries.Geometry> lambert93Geometries)
    {
        if (lambert93Geometries.Count == 0)
            throw new ArgumentException("Au moins une géométrie est requise pour l'union.", nameof(lambert93Geometries));

        var union = lambert93Geometries
            .Select(g => _factory2154.CreateGeometry(g))
            .Aggregate((a, b) => a.Union(b));

        return AsMultiPolygon(union, _factory2154);
    }

    public ContiguityResult CheckContiguity(IReadOnlyList<IdentifiedGeometry> parcels)
    {
        if (parcels.Count <= 1)
            return new ContiguityResult(true, Array.Empty<Guid>());

        // Build adjacency by proximity (touching or within a small tolerance).
        var adjacency = new List<int>[parcels.Count];
        for (var i = 0; i < parcels.Count; i++)
            adjacency[i] = new List<int>();

        for (var i = 0; i < parcels.Count; i++)
            for (var j = i + 1; j < parcels.Count; j++)
            {
                if (parcels[i].Geometry.IsWithinDistance(parcels[j].Geometry, ContiguityToleranceMeters))
                {
                    adjacency[i].Add(j);
                    adjacency[j].Add(i);
                }
            }

        // BFS from node 0; anything unreachable breaks continuity.
        var visited = new bool[parcels.Count];
        var queue = new Queue<int>();
        queue.Enqueue(0);
        visited[0] = true;
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var next in adjacency[current])
            {
                if (!visited[next])
                {
                    visited[next] = true;
                    queue.Enqueue(next);
                }
            }
        }

        var breaking = new List<Guid>();
        for (var i = 0; i < parcels.Count; i++)
            if (!visited[i])
                breaking.Add(parcels[i].Id);

        return new ContiguityResult(breaking.Count == 0, breaking);
    }

    private static NetTopologySuite.Geometries.Geometry Transform(
        NetTopologySuite.Geometries.Geometry input, MathTransform transform, GeometryFactory targetFactory)
    {
        var clone = targetFactory.CreateGeometry(input);
        clone.Apply(new MathTransformFilter(transform));
        clone.GeometryChanged();
        return clone;
    }

    private static MultiPolygon AsMultiPolygon(
        NetTopologySuite.Geometries.Geometry geometry, GeometryFactory factory)
    {
        switch (geometry)
        {
            case MultiPolygon mp:
                return mp;
            case Polygon p:
                return factory.CreateMultiPolygon(new[] { p });
            default:
                var polygons = new List<Polygon>();
                for (var i = 0; i < geometry.NumGeometries; i++)
                    if (geometry.GetGeometryN(i) is Polygon poly)
                        polygons.Add(poly);
                return factory.CreateMultiPolygon(polygons.ToArray());
        }
    }

    private sealed class MathTransformFilter : ICoordinateSequenceFilter
    {
        private readonly MathTransform _transform;
        public MathTransformFilter(MathTransform transform) => _transform = transform;

        public bool Done => false;
        public bool GeometryChanged => true;

        public void Filter(CoordinateSequence seq, int index)
        {
            var x = seq.GetX(index);
            var y = seq.GetY(index);
            var (nx, ny) = _transform.Transform(x, y);
            seq.SetX(index, nx);
            seq.SetY(index, ny);
        }
    }
}

namespace LandAggregator.Domain.Common;

/// <summary>
/// Mandatory business disclaimers. The product must never present V0 outputs as
/// legal, fiscal, urban-planning or financial advice.
/// </summary>
public static class Disclaimers
{
    public const string General =
        "Cette application fournit une pré-analyse indicative fondée sur des données et règles " +
        "simplifiées. Elle ne remplace pas une étude d'urbanisme, une validation réglementaire, " +
        "une analyse cadastrale officielle, une étude architecturale, une étude financière ou une " +
        "décision d'investissement.";

    public const string Feasibility =
        "Ce scénario est une pré-estimation indicative. Il ne remplace pas une étude d'urbanisme, " +
        "une étude architecturale, une étude technique, une étude financière ou une validation " +
        "réglementaire.";

    public const string Zoning =
        "Les coefficients de zonage utilisés sont illustratifs et ne représentent pas un calcul " +
        "légal de constructibilité.";
}

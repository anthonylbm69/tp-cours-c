namespace AutoNova.Structure.Options;

// Partie B.4 : appliquer les options choisies sur le site, à partir de leurs codes
public static class Configurateur
{
    // Un code = une fabrique de décorateur : ni switch ni if par code
    private static readonly Dictionary<string, Func<IVehicule, IVehicule>> Options = new()
    {
        ["GPS"] = v => new Gps(v),
        ["TOIT"] = v => new ToitOuvrant(v),
        ["ATT"] = v => new Attelage(v),
        ["GAR5"] = v => new ExtensionGarantie(v),
    };

    public static IVehicule Appliquer(IVehicule vehicule, IEnumerable<string> codes)
    {
        foreach (var code in codes)
        {
            if (!Options.TryGetValue(code, out var decorer))
                throw new ArgumentException($"Code d'option inconnu : {code}", nameof(codes));
            vehicule = decorer(vehicule);
        }
        return vehicule;
    }
}

namespace AutoNova.Comportement.Configurateur;

/// <summary>Les packs du configurateur (fourni, utilise la partie B.3).</summary>
public static class Packs
{
    public static ICommande Famille(Configuration config) =>
        new MacroCommande("Pack Famille",
            new ChangerCouleur(config, "gris"),
            new AjouterOption(config, "GPS"),
            new AjouterOption(config, "ATT"));
}

namespace AutoNova.Structure.Options;

/// <summary>Le composant : un véhicule, avec ou sans options.</summary>
public interface IVehicule
{
    string Description { get; }
    decimal PrixHt { get; }
}

/// <summary>Le composant concret : un modèle nu.</summary>
public class Modele(string nom, decimal prixHt) : IVehicule
{
    public string Description => nom;
    public decimal PrixHt => prixHt;
}

public static class Modeles
{
    public static IVehicule AsterE() => new Modele("Aster E", 24_900m);
    public static IVehicule Volt() => new Modele("Volt", 31_500m);
    public static IVehicule Lynx() => new Modele("Lynx", 18_900m);
}

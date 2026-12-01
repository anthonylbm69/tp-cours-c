namespace AutoNova.Creation.Domaine;

public enum TypeVehicule { Automobile, Scooter }

public enum Energie { Electrique, Essence }

public record Modele(string Nom, TypeVehicule Type, Energie Energie, decimal PrixHt);

/// <summary>Une option. <c>ReserveeA</c> vaut null si l'option convient à tous les types de véhicule.</summary>
public record Option(string Code, string Libelle, decimal PrixHt, TypeVehicule? ReserveeA = null);

/// <summary>Les modèles et options vendus par AutoNova.</summary>
public static class Catalogue
{
    public static readonly Modele AsterE = new("Aster E", TypeVehicule.Automobile, Energie.Electrique, 24_900m);
    public static readonly Modele Volt = new("Volt", TypeVehicule.Automobile, Energie.Electrique, 31_500m);
    public static readonly Modele Lynx = new("Lynx", TypeVehicule.Automobile, Energie.Essence, 18_900m);
    public static readonly Modele Zip = new("Zip", TypeVehicule.Scooter, Energie.Electrique, 3_490m);

    public static readonly Option Gps = new("GPS", "GPS connecté", 450m);
    public static readonly Option ToitOuvrant = new("TOIT", "Toit ouvrant", 900m, TypeVehicule.Automobile);
    public static readonly Option Attelage = new("ATT", "Attelage", 650m, TypeVehicule.Automobile);
    public static readonly Option TopCase = new("TOP", "Top case", 190m, TypeVehicule.Scooter);
}

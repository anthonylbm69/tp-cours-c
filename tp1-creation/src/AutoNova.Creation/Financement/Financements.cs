namespace AutoNova.Creation.Financement;

/// <summary>Un mode de financement (le produit du Factory Method).</summary>
public interface IFinancement
{
    string Nom { get; }
    int DureeMois { get; }
    decimal Mensualite(decimal montantTtc);
    decimal CoutTotal(decimal montantTtc);
}

public class PaiementComptant : IFinancement
{
    public string Nom => "Comptant";
    public int DureeMois => 0;
    public decimal Mensualite(decimal montantTtc) => 0m;
    public decimal CoutTotal(decimal montantTtc) => montantTtc;
}

/// <summary>Crédit à intérêts simples : coût total = montant × (1 + taux annuel × durée en années).</summary>
public class CreditClassique(decimal tauxAnnuel, int dureeMois) : IFinancement
{
    public string Nom => $"Crédit {dureeMois} mois";
    public int DureeMois => dureeMois;
    public decimal CoutTotal(decimal montantTtc) => Math.Round(montantTtc * (1 + tauxAnnuel * dureeMois / 12m), 2);
    public decimal Mensualite(decimal montantTtc) => Math.Round(CoutTotal(montantTtc) / dureeMois, 2);
}

// Partie A.3 : location avec option d'achat (voir l'énoncé pour les règles de calcul)
public class LocationAvecOptionAchat : IFinancement
{
    public string Nom => "LOA 36 mois";
    public int DureeMois => 36;
    public decimal Mensualite(decimal montantTtc) => Math.Round(montantTtc * 0.022m, 2);
    public decimal CoutTotal(decimal montantTtc) => 36 * Mensualite(montantTtc) + Math.Round(montantTtc * 0.40m, 2);
}

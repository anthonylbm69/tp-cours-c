namespace AutoNova.Structure.Paiement;

public enum StatutPaiement { Accepte, Refuse, Indisponible }

public record ResultatPaiement(StatutPaiement Statut, string Message)
{
    public bool Accepte => Statut == StatutPaiement.Accepte;
}

/// <summary>La cible : ce que le code d'AutoNova attend d'un prestataire de paiement.</summary>
public interface IServicePaiement
{
    ResultatPaiement Payer(string moyen, decimal montantEuros);
}

/// <summary>Le client de la cible. Il ne connaît aucun prestataire.</summary>
public class Caisse(IServicePaiement paiement)
{
    public string Encaisser(string moyen, decimal montantEuros)
    {
        var resultat = paiement.Payer(moyen, montantEuros);
        return $"{resultat.Statut} : {resultat.Message}";
    }
}

using Stripo.Api;

namespace AutoNova.Structure.Paiement;

// Partie A.2
public class AdaptateurStripo(StripoGateway stripo) : IServicePaiement
{
    public ResultatPaiement Payer(string moyen, decimal montantEuros)
    {
        // Le double n'existe qu'ici, au dernier moment : le code métier reste en decimal
        var reponse = stripo.CreateCharge(new ChargeRequest((double)montantEuros, moyen, "Commande AutoNova"));

        return reponse.Status == "succeeded"
            ? new ResultatPaiement(StatutPaiement.Accepte, "Paiement accepté")
            : new ResultatPaiement(StatutPaiement.Refuse, $"Paiement refusé ({reponse.FailureCode})");
    }
}

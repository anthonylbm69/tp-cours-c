using PayFlux.Sdk;

namespace AutoNova.Structure.Paiement;

// Partie A.1
public class AdaptateurPayFlux(PayFluxClient payFlux) : IServicePaiement
{
    private const int PlafondDepasse = 51;

    public ResultatPaiement Payer(string moyen, decimal montantEuros)
    {
        try
        {
            var centimes = (long)Math.Round(montantEuros * 100);   // convertit les unités
            var code = payFlux.Debit(moyen, centimes, "EUR");       // délègue

            return code switch                                      // traduit la réponse
            {
                0 => new ResultatPaiement(StatutPaiement.Accepte, "Paiement accepté"),
                PlafondDepasse => new ResultatPaiement(StatutPaiement.Refuse, "Plafond de la carte dépassé"),
                _ => new ResultatPaiement(StatutPaiement.Refuse, $"Paiement refusé (code {code})"),
            };
        }
        catch (PayFluxException)                                    // traduit les erreurs
        {
            return new ResultatPaiement(StatutPaiement.Indisponible, "Service de paiement indisponible");
        }
    }
}

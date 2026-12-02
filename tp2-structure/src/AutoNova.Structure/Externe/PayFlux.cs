// ============================================================================
//  Bibliothèque du prestataire PayFlux. NE PAS MODIFIER : ce code ne vous appartient pas.
// ============================================================================
namespace PayFlux.Sdk;

public class PayFluxException(string message) : Exception(message);

public class PayFluxClient
{
    /// <summary>Débite une carte. Montant en CENTIMES.</summary>
    /// <returns>0 : accepté · 5 : refusé par la banque · 51 : plafond dépassé</returns>
    /// <exception cref="PayFluxException">Le service est indisponible.</exception>
    public int Debit(string cardToken, long amountCents, string currency)
    {
        if (currency != "EUR") throw new ArgumentException("Only EUR is supported", nameof(currency));
        if (cardToken == "tok_panne") throw new PayFluxException("Gateway timeout");
        if (cardToken == "tok_refus") return 5;
        return amountCents > 5_000_000 ? 51 : 0;
    }
}

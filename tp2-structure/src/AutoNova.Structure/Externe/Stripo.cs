// ============================================================================
//  Bibliothèque du prestataire Stripo. NE PAS MODIFIER : ce code ne vous appartient pas.
// ============================================================================
namespace Stripo.Api;

public record ChargeRequest(double Amount, string Source, string Description);

public record ChargeResponse(string Status, string? FailureCode);

public class StripoGateway
{
    /// <summary>Status vaut "succeeded" ou "failed". Montant en euros, en double.</summary>
    public ChargeResponse CreateCharge(ChargeRequest request) =>
        request.Source == "src_refus" || request.Amount > 80_000
            ? new ChargeResponse("failed", "card_declined")
            : new ChargeResponse("succeeded", null);
}

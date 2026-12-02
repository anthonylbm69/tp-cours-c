namespace AutoNova.Structure.Tests;

public class PartieA_Adapter
{
    private static IServicePaiement PayFlux() => new AdaptateurPayFlux(new PayFluxClient());
    private static IServicePaiement Stripo() => new AdaptateurStripo(new StripoGateway());

    [Fact]
    public void A1_Un_paiement_PayFlux_normal_est_accepte()
    {
        var resultat = PayFlux().Payer("tok_4242", 29_880m);

        Assert.Equal(new ResultatPaiement(StatutPaiement.Accepte, "Paiement accepté"), resultat);
    }

    [Fact]
    public void A1_Le_montant_est_converti_en_centimes() =>
        // 50 000,00 € = 5 000 000 centimes : juste au plafond, donc accepté
        Assert.True(PayFlux().Payer("tok_4242", 50_000m).Accepte);

    [Fact]
    public void A1_Un_centime_de_trop_depasse_le_plafond()
    {
        var resultat = PayFlux().Payer("tok_4242", 50_000.01m);

        Assert.Equal(new ResultatPaiement(StatutPaiement.Refuse, "Plafond de la carte dépassé"), resultat);
    }

    [Fact]
    public void A1_Un_refus_bancaire_donne_son_code()
    {
        var resultat = PayFlux().Payer("tok_refus", 100m);

        Assert.Equal(new ResultatPaiement(StatutPaiement.Refuse, "Paiement refusé (code 5)"), resultat);
    }

    [Fact]
    public void A1_Une_panne_PayFlux_ne_remonte_pas_d_exception()
    {
        var resultat = PayFlux().Payer("tok_panne", 100m);

        Assert.Equal(new ResultatPaiement(StatutPaiement.Indisponible, "Service de paiement indisponible"), resultat);
    }

    [Fact]
    public void A2_Un_paiement_Stripo_normal_est_accepte() =>
        Assert.Equal(new ResultatPaiement(StatutPaiement.Accepte, "Paiement accepté"), Stripo().Payer("src_4242", 29_880m));

    [Fact]
    public void A2_Un_refus_Stripo_donne_sa_raison() =>
        Assert.Equal(new ResultatPaiement(StatutPaiement.Refuse, "Paiement refusé (card_declined)"),
            Stripo().Payer("src_refus", 100m));

    [Fact]
    public void A3_La_caisse_fonctionne_avec_les_deux_prestataires_sans_les_connaitre()
    {
        Assert.Equal("Accepte : Paiement accepté", new Caisse(PayFlux()).Encaisser("tok_4242", 100m));
        Assert.Equal("Accepte : Paiement accepté", new Caisse(Stripo()).Encaisser("src_4242", 100m));
    }
}

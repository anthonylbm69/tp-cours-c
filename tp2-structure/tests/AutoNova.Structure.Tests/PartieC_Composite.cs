namespace AutoNova.Structure.Tests;

public class PartieC_Composite
{
    private static Lot Flotte()
    {
        var utilitaires = new Lot("Utilitaires")
            .Ajouter(new Attelage(Modeles.Lynx()))
            .Ajouter(new Attelage(Modeles.Lynx()));

        return new Lot("Flotte Transports Rhône")
            .Ajouter(utilitaires)
            .Ajouter(new Gps(Modeles.Volt()));
    }

    [Fact]
    public void C1_Un_vehicule_vendu_reprend_le_vehicule_decore()
    {
        IElementVendable element = new VehiculeVendu(new Gps(Modeles.AsterE()));

        Assert.Equal("Aster E + GPS", element.Nom);
        Assert.Equal(25_350m, element.PrixHt);
        Assert.Equal(1, element.NombreVehicules);
    }

    [Fact]
    public void C2_Un_lot_vide_ne_contient_rien()
    {
        var lot = new Lot("Vide");

        Assert.Equal(0m, lot.PrixHt);
        Assert.Equal(0, lot.NombreVehicules);
    }

    [Fact]
    public void C2_Un_lot_additionne_ses_elements()
    {
        var lot = new Lot("Duo").Ajouter(Modeles.AsterE()).Ajouter(Modeles.Lynx());

        Assert.Equal(43_800m, lot.PrixHt);
        Assert.Equal(2, lot.NombreVehicules);
    }

    [Fact]
    public void C2_Un_lot_de_lots_additionne_a_tous_les_niveaux()
    {
        var flotte = Flotte();

        Assert.Equal(3, flotte.NombreVehicules);
        Assert.Equal(71_050m, flotte.PrixHt);
    }

    [Fact]
    public void C2_Le_client_traite_vehicule_et_lot_de_la_meme_facon()
    {
        List<IElementVendable> commande = [Flotte(), new VehiculeVendu(Modeles.AsterE())];

        Assert.Equal(95_950m, commande.Sum(e => e.PrixHt));
        Assert.Equal(4, commande.Sum(e => e.NombreVehicules));
    }

    [Fact]
    public void C3_Les_lignes_affichent_l_arbre_avec_indentation()
    {
        string[] attendu =
        [
            "Flotte Transports Rhône (3 véhicules) : 71050 €",
            "  Utilitaires (2 véhicules) : 39100 €",
            "    Lynx + attelage : 19550 €",
            "    Lynx + attelage : 19550 €",
            "  Volt + GPS : 31950 €",
        ];

        Assert.Equal(attendu, Flotte().Lignes());
    }

    [Fact]
    public void C4_Un_lot_ne_peut_pas_s_ajouter_a_lui_meme()
    {
        var lot = new Lot("Boucle");

        Assert.Throws<InvalidOperationException>(() => lot.Ajouter(lot));
    }

    [Fact]
    public void C4_Un_lot_ne_peut_pas_contenir_un_lot_qui_le_contient()
    {
        var parent = new Lot("Parent");
        var enfant = new Lot("Enfant");
        var petitEnfant = new Lot("Petit-enfant");
        parent.Ajouter(enfant);
        enfant.Ajouter(petitEnfant);

        Assert.Throws<InvalidOperationException>(() => petitEnfant.Ajouter(parent));
        Assert.Empty(petitEnfant.Elements);
    }
}

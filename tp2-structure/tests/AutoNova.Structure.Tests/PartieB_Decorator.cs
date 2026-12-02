namespace AutoNova.Structure.Tests;

public class PartieB_Decorator
{
    [Fact]
    public void B1_Un_decorateur_sans_redefinition_delegue_tout()
    {
        var neutre = new OptionNeutre(Modeles.AsterE());

        Assert.Equal("Aster E", neutre.Description);
        Assert.Equal(24_900m, neutre.PrixHt);
    }

    private sealed class OptionNeutre(IVehicule vehicule) : Option(vehicule);

    [Fact]
    public void B2_Une_option_ajoute_son_prix_et_sa_description()
    {
        IVehicule vehicule = new Gps(Modeles.AsterE());

        Assert.Equal("Aster E + GPS", vehicule.Description);
        Assert.Equal(25_350m, vehicule.PrixHt);
    }

    [Fact]
    public void B2_Les_options_se_combinent_dans_l_ordre_d_ajout()
    {
        IVehicule vehicule = new Attelage(new ToitOuvrant(new Gps(Modeles.Volt())));

        Assert.Equal("Volt + GPS + toit ouvrant + attelage", vehicule.Description);
        Assert.Equal(33_500m, vehicule.PrixHt);
    }

    [Fact]
    public void B2_Une_option_peut_etre_prise_deux_fois()
    {
        IVehicule vehicule = new Gps(new Gps(Modeles.Lynx()));

        Assert.Equal(19_800m, vehicule.PrixHt);
    }

    [Fact]
    public void B3_La_garantie_coute_5_pourcent_de_ce_qu_elle_enveloppe()
    {
        IVehicule vehicule = new ExtensionGarantie(Modeles.AsterE());

        Assert.Equal("Aster E + garantie 5 ans", vehicule.Description);
        Assert.Equal(26_145m, vehicule.PrixHt);
    }

    [Fact]
    public void B3_L_ordre_des_decorateurs_change_le_prix()
    {
        IVehicule garantieEnDernier = new ExtensionGarantie(new Gps(Modeles.AsterE()));
        IVehicule garantieEnPremier = new Gps(new ExtensionGarantie(Modeles.AsterE()));

        Assert.Equal(26_617.50m, garantieEnDernier.PrixHt);
        Assert.Equal(26_595m, garantieEnPremier.PrixHt);
    }

    [Fact]
    public void B4_Le_configurateur_applique_les_codes_dans_l_ordre()
    {
        var vehicule = Configurateur.Appliquer(Modeles.AsterE(), ["GPS", "TOIT", "GAR5"]);

        Assert.Equal("Aster E + GPS + toit ouvrant + garantie 5 ans", vehicule.Description);
        Assert.Equal(27_562.50m, vehicule.PrixHt);
    }

    [Fact]
    public void B4_Sans_code_le_vehicule_est_inchange()
    {
        var modele = Modeles.Lynx();

        Assert.Same(modele, Configurateur.Appliquer(modele, []));
    }

    [Fact]
    public void B4_Un_code_inconnu_est_refuse()
    {
        var erreur = Assert.Throws<ArgumentException>(() => Configurateur.Appliquer(Modeles.Lynx(), ["GPS", "JANTES"]));

        Assert.Contains("JANTES", erreur.Message);
    }
}

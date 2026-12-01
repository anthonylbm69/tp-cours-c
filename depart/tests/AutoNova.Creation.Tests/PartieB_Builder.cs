namespace AutoNova.Creation.Tests;

public class PartieB_Builder
{
    private static ConfigurationBuilder NouveauBuilder() => new(new ParametresVente());

    [Fact]
    public void B1_Le_prix_additionne_modele_et_options_puis_applique_la_TVA()
    {
        var builder = NouveauBuilder();
        builder.PourModele(Catalogue.AsterE);
        builder.EnCouleur("rouge");
        builder.AvecOption(Catalogue.Gps);
        builder.AvecOption(Catalogue.ToitOuvrant);

        var configuration = builder.Resultat();

        Assert.Equal(Catalogue.AsterE, configuration.Modele);
        Assert.Equal("rouge", configuration.Couleur);
        Assert.Equal([Catalogue.Gps, Catalogue.ToitOuvrant], configuration.Options);
        Assert.Equal(26_250m, configuration.PrixHt);
        Assert.Equal(31_500m, configuration.PrixTtc);
    }

    [Fact]
    public void B1_La_couleur_par_defaut_est_blanc()
    {
        var builder = NouveauBuilder();
        builder.PourModele(Catalogue.Lynx);

        Assert.Equal("blanc", builder.Resultat().Couleur);
    }

    [Fact]
    public void B1_Une_option_ajoutee_deux_fois_n_est_comptee_qu_une_fois()
    {
        var builder = NouveauBuilder();
        builder.PourModele(Catalogue.Lynx);
        builder.AvecOption(Catalogue.Gps);
        builder.AvecOption(Catalogue.Gps);

        var configuration = builder.Resultat();

        Assert.Single(configuration.Options);
        Assert.Equal(19_350m, configuration.PrixHt);
    }

    [Fact]
    public void B1_Sans_modele_le_resultat_est_refuse()
    {
        var builder = NouveauBuilder();
        builder.AvecOption(Catalogue.Gps);

        Assert.Throws<InvalidOperationException>(() => builder.Resultat());
    }

    [Fact]
    public void B1_Une_option_reservee_a_un_autre_type_est_refusee()
    {
        var builder = NouveauBuilder();
        builder.PourModele(Catalogue.Zip);
        builder.AvecOption(Catalogue.Attelage);

        var erreur = Assert.Throws<InvalidOperationException>(() => builder.Resultat());
        Assert.Contains("Attelage", erreur.Message);
    }

    [Fact]
    public void B1_Une_configuration_produite_ne_change_plus()
    {
        var builder = NouveauBuilder();
        builder.PourModele(Catalogue.Lynx);
        var premiere = builder.Resultat();

        builder.AvecOption(Catalogue.Gps);

        Assert.Empty(premiere.Options);
    }

    private sealed class TvaReduite : IParametresVente
    {
        public decimal TauxTva => 0.10m;
        public decimal TauxCreditSociete => 0.049m;
    }

    [Fact]
    public void B1_La_TVA_vient_des_parametres_recus()
    {
        var builder = new ConfigurationBuilder(new TvaReduite());
        builder.PourModele(Catalogue.AsterE);

        Assert.Equal(27_390m, builder.Resultat().PrixTtc);
    }

    [Fact]
    public void B2_Le_pack_famille_produit_une_configuration()
    {
        var configuration = new Packs().Famille(NouveauBuilder(), Catalogue.Volt);

        Assert.Equal("gris", configuration.Couleur);
        Assert.Equal([Catalogue.Gps, Catalogue.Attelage], configuration.Options);
        Assert.Equal(39_120m, configuration.PrixTtc);
    }

    [Fact]
    public void B2_Le_pack_urbain_produit_une_configuration_de_scooter()
    {
        var configuration = new Packs().Urbain(NouveauBuilder(), Catalogue.Zip);

        Assert.Equal("blanc", configuration.Couleur);
        Assert.Equal([Catalogue.Gps, Catalogue.TopCase], configuration.Options);
        Assert.Equal(4_956m, configuration.PrixTtc);
    }

    [Fact]
    public void B2_Le_pack_famille_sur_un_scooter_est_refuse_par_le_builder() =>
        Assert.Throws<InvalidOperationException>(() => new Packs().Famille(NouveauBuilder(), Catalogue.Zip));

    [Fact]
    public void B3_Les_memes_packs_produisent_une_fiche_texte()
    {
        var fiche = new Packs().Famille(new FicheTexteBuilder(), Catalogue.Volt);

        Assert.Equal("Volt · gris\n+ GPS connecté\n+ Attelage", fiche);
    }

    [Fact]
    public void B3_Fiche_texte_sans_option()
    {
        var builder = new FicheTexteBuilder();
        builder.PourModele(Catalogue.Lynx);

        Assert.Equal("Lynx · blanc", builder.Resultat());
    }
}

namespace AutoNova.Comportement.Tests;

public class PartieB_Command
{
    private static Configuration Volt(params string[] options)
    {
        var config = new Configuration("Volt");
        foreach (var option in options)
            config.Ajouter(option);
        return config;
    }

    [Fact]
    public void B1_Ajouter_une_option_puis_annuler()
    {
        var config = Volt();
        var commande = new AjouterOption(config, "GPS");

        commande.Executer();
        Assert.Equal(["GPS"], config.Options);

        commande.Annuler();
        Assert.Empty(config.Options);
        Assert.Equal("Ajouter GPS", commande.Libelle);
    }

    [Fact]
    public void B1_Ajouter_une_option_deja_presente_est_refuse()
    {
        var config = Volt("GPS");

        var erreur = Assert.Throws<InvalidOperationException>(
            () => new AjouterOption(config, "GPS").Executer());

        Assert.Contains("GPS", erreur.Message);
        Assert.Equal(["GPS"], config.Options);
    }

    [Fact]
    public void B1_Changer_la_couleur_puis_annuler_remet_l_ancienne()
    {
        var config = Volt();
        config.Couleur = "noir";
        var commande = new ChangerCouleur(config, "rouge");

        commande.Executer();
        Assert.Equal("rouge", config.Couleur);

        commande.Annuler();
        Assert.Equal("noir", config.Couleur);
    }

    [Fact]
    public void B1_Retirer_une_option_puis_annuler_la_remet_a_sa_place()
    {
        var config = Volt("GPS", "TOIT", "ATT");
        var commande = new RetirerOption(config, "TOIT");

        commande.Executer();
        Assert.Equal(["GPS", "ATT"], config.Options);

        commande.Annuler();
        Assert.Equal(["GPS", "TOIT", "ATT"], config.Options);
    }

    [Fact]
    public void B1_Retirer_une_option_absente_est_refuse()
    {
        var config = Volt("GPS");

        Assert.Throws<InvalidOperationException>(() => new RetirerOption(config, "ATT").Executer());
    }

    [Fact]
    public void B2_Annuler_defait_les_commandes_dans_l_ordre_inverse()
    {
        var config = Volt();
        var historique = new Historique();
        historique.Executer(new ChangerCouleur(config, "rouge"));
        historique.Executer(new AjouterOption(config, "GPS"));
        historique.Executer(new AjouterOption(config, "TOIT"));

        Assert.True(historique.Annuler());
        Assert.Equal("Volt rouge [GPS]", config.ToString());

        Assert.True(historique.Annuler());
        Assert.True(historique.Annuler());
        Assert.Equal("Volt blanc []", config.ToString());
        Assert.False(historique.PeutAnnuler);
    }

    [Fact]
    public void B2_Annuler_sans_rien_a_annuler_renvoie_false()
    {
        var historique = new Historique();

        Assert.False(historique.Annuler());
        Assert.False(historique.Retablir());
    }

    [Fact]
    public void B2_Retablir_rejoue_la_derniere_commande_annulee()
    {
        var config = Volt();
        var historique = new Historique();
        historique.Executer(new AjouterOption(config, "GPS"));
        historique.Executer(new AjouterOption(config, "TOIT"));
        historique.Annuler();
        historique.Annuler();

        Assert.True(historique.Retablir());

        Assert.Equal(["GPS"], config.Options);
        Assert.Equal(["Ajouter GPS"], historique.Libelles);
        Assert.True(historique.PeutRetablir);
    }

    [Fact]
    public void B2_Une_nouvelle_commande_efface_les_retablissements()
    {
        var config = Volt();
        var historique = new Historique();
        historique.Executer(new AjouterOption(config, "GPS"));
        historique.Annuler();

        historique.Executer(new ChangerCouleur(config, "bleu"));

        Assert.False(historique.PeutRetablir);
        Assert.False(historique.Retablir());
    }

    [Fact]
    public void B2_Une_commande_qui_echoue_n_entre_pas_dans_l_historique()
    {
        var config = Volt();
        var historique = new Historique();
        historique.Executer(new AjouterOption(config, "GPS"));

        Assert.Throws<InvalidOperationException>(
            () => historique.Executer(new AjouterOption(config, "GPS")));

        Assert.Equal(["Ajouter GPS"], historique.Libelles);
        historique.Annuler();
        Assert.Empty(config.Options);
    }

    [Fact]
    public void B3_Le_pack_s_applique_et_s_annule_en_une_seule_fois()
    {
        var config = Volt("TOIT");
        var historique = new Historique();

        historique.Executer(Packs.Famille(config));
        Assert.Equal("Volt gris [TOIT, GPS, ATT]", config.ToString());
        Assert.Equal(["Pack Famille"], historique.Libelles);

        historique.Annuler();
        Assert.Equal("Volt blanc [TOIT]", config.ToString());
    }

    [Fact]
    public void B3_Une_macro_s_annule_dans_l_ordre_inverse()
    {
        var config = Volt();
        var macro = new MacroCommande("Essais de couleur",
            new ChangerCouleur(config, "rouge"),
            new ChangerCouleur(config, "noir"));

        macro.Executer();
        Assert.Equal("noir", config.Couleur);

        macro.Annuler();
        Assert.Equal("blanc", config.Couleur);
    }

    [Fact]
    public void B3_Une_macro_qui_echoue_ne_laisse_aucune_trace()
    {
        var config = Volt("ATT");

        Assert.Throws<InvalidOperationException>(() => Packs.Famille(config).Executer());

        Assert.Equal("Volt blanc [ATT]", config.ToString());
    }
}

namespace AutoNova.Comportement.Tests;

public class Bonus_Memento
{
    [Fact]
    public void Bonus_Restaurer_remet_l_etat_sauvegarde()
    {
        var config = new Configuration("Aster E") { Couleur = "rouge" };
        config.Ajouter("GPS");
        var sauvegarde = config.Sauvegarder();

        config.Couleur = "noir";
        config.Ajouter("TOIT");
        config.Restaurer(sauvegarde);

        Assert.Equal("Aster E rouge [GPS]", config.ToString());
    }

    [Fact]
    public void Bonus_La_sauvegarde_est_opaque_et_independante()
    {
        var config = new Configuration("Aster E");
        config.Ajouter("GPS");
        var sauvegarde = config.Sauvegarder();
        config.Ajouter("TOIT");

        // Le type réel de la sauvegarde est privé : personne d'autre ne peut la lire
        Assert.True(sauvegarde.GetType().IsNestedPrivate);
        Assert.Empty(typeof(IInstantane).GetMembers());

        config.Restaurer(sauvegarde);
        Assert.Equal(["GPS"], config.Options);
    }

    [Fact]
    public void Bonus_Reinitialiser_s_annule_grace_au_memento()
    {
        var config = new Configuration("Volt") { Couleur = "gris" };
        config.Ajouter("GPS");
        config.Ajouter("ATT");
        var historique = new Historique();

        historique.Executer(new Reinitialiser(config));
        Assert.Equal("Volt blanc []", config.ToString());

        historique.Annuler();
        Assert.Equal("Volt gris [GPS, ATT]", config.ToString());
    }
}

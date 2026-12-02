namespace AutoNova.Structure.Tests;

public class Bonus_Proxy
{
    /// <summary>Une horloge qu'on avance à la main : le test ne dépend pas de l'heure réelle.</summary>
    private sealed class HorlogeManuelle : TimeProvider
    {
        private DateTimeOffset _maintenant = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => _maintenant;
        public void Avancer(TimeSpan duree) => _maintenant += duree;
    }

    [Fact]
    public void Bonus_Deux_demandes_rapprochees_ne_font_qu_un_appel()
    {
        var reel = new ServiceTarifsConstructeur();
        IServiceTarifs tarifs = new ProxyTarifsEnCache(reel, new HorlogeManuelle());

        Assert.Equal(31_500m, tarifs.PrixDuJour("Volt"));
        Assert.Equal(31_500m, tarifs.PrixDuJour("Volt"));
        Assert.Equal(1, reel.NombreAppels);
    }

    [Fact]
    public void Bonus_Chaque_modele_a_son_entree_dans_le_cache()
    {
        var reel = new ServiceTarifsConstructeur();
        IServiceTarifs tarifs = new ProxyTarifsEnCache(reel, new HorlogeManuelle());

        tarifs.PrixDuJour("Volt");
        Assert.Equal(24_900m, tarifs.PrixDuJour("Aster E"));
        Assert.Equal(2, reel.NombreAppels);
    }

    [Fact]
    public void Bonus_Apres_une_heure_le_prix_est_redemande()
    {
        var reel = new ServiceTarifsConstructeur();
        var horloge = new HorlogeManuelle();
        IServiceTarifs tarifs = new ProxyTarifsEnCache(reel, horloge);

        tarifs.PrixDuJour("Volt");
        horloge.Avancer(TimeSpan.FromMinutes(59));
        tarifs.PrixDuJour("Volt");
        Assert.Equal(1, reel.NombreAppels);

        horloge.Avancer(TimeSpan.FromMinutes(1));
        tarifs.PrixDuJour("Volt");
        Assert.Equal(2, reel.NombreAppels);
    }
}

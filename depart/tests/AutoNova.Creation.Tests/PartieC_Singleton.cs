using System.Collections.Concurrent;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace AutoNova.Creation.Tests;

public class PartieC_Singleton
{
    [Fact]
    public void C1_Personne_ne_peut_creer_ni_deriver_ParametresVenteGlobaux()
    {
        var type = typeof(ParametresVenteGlobaux);

        Assert.Empty(type.GetConstructors(BindingFlags.Instance | BindingFlags.Public));
        Assert.True(type.IsSealed);
    }

    // Seul test qui touche à Instance : il doit être le premier accès, pour que la course ait lieu.
    [Fact]
    public void C1_Huit_threads_simultanes_obtiennent_la_meme_instance_creee_une_seule_fois()
    {
        using var depart = new ManualResetEventSlim();
        var obtenues = new ConcurrentBag<ParametresVenteGlobaux>();
        var erreurs = new ConcurrentBag<Exception>();
        var threads = Enumerable.Range(0, 8)
            .Select(_ => new Thread(() =>
            {
                depart.Wait();
                try { obtenues.Add(ParametresVenteGlobaux.Instance); }
                catch (Exception e) { erreurs.Add(e); }   // une exception non capturée arrêterait tous les tests
            }))
            .ToList();

        threads.ForEach(t => t.Start());
        depart.Set();                       // tous les threads démarrent en même temps
        threads.ForEach(t => t.Join());

        Assert.Empty(erreurs);
        Assert.Single(obtenues.Distinct());
        Assert.Equal(1, ParametresVenteGlobaux.NombreInstancesCreees);
        Assert.Equal(0.20m, ParametresVenteGlobaux.Instance.TauxTva);
    }

    private static ServiceProvider Fournisseur() =>
        new ServiceCollection().AjouterAutoNova().BuildServiceProvider();

    [Fact]
    public void C2_Le_conteneur_fournit_toujours_les_memes_parametres()
    {
        using var fournisseur = Fournisseur();

        var a = fournisseur.GetRequiredService<IParametresVente>();
        var b = fournisseur.GetRequiredService<IParametresVente>();

        Assert.IsType<ParametresVente>(a);
        Assert.Same(a, b);
    }

    [Fact]
    public void C2_Chaque_demande_donne_un_nouveau_builder()
    {
        using var fournisseur = Fournisseur();

        Assert.NotSame(fournisseur.GetRequiredService<ConfigurationBuilder>(),
                       fournisseur.GetRequiredService<ConfigurationBuilder>());
    }

    [Fact]
    public void C2_Le_directeur_est_partage()
    {
        using var fournisseur = Fournisseur();

        Assert.Same(fournisseur.GetRequiredService<Packs>(), fournisseur.GetRequiredService<Packs>());
    }

    [Fact]
    public void C2_Le_conteneur_assemble_un_pack_complet()
    {
        using var fournisseur = Fournisseur();
        var packs = fournisseur.GetRequiredService<Packs>();

        var configuration = packs.Famille(fournisseur.GetRequiredService<ConfigurationBuilder>(), Catalogue.Volt);

        Assert.Equal(39_120m, configuration.PrixTtc);
    }

    [Fact]
    public void C2_Le_conseiller_societe_recoit_les_parametres_du_conteneur()
    {
        using var fournisseur = Fournisseur();

        var proposition = fournisseur.GetRequiredService<ConseillerSociete>().Proposer("Transports Rhône", 29_880m);

        Assert.Equal(744.51m, proposition.Mensualite);
    }
}

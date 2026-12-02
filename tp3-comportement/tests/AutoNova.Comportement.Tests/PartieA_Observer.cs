namespace AutoNova.Comportement.Tests;

public class PartieA_Observer
{
    /// <summary>Un observateur espion, qui note ce qu'il reçoit.</summary>
    private sealed class Espion : IObservateurCommande
    {
        public List<(string Numero, Statut Ancien, Statut Nouveau)> Recus { get; } = [];

        public void StatutModifie(Commande commande, Statut ancien, Statut nouveau) =>
            Recus.Add((commande.Numero, ancien, nouveau));
    }

    private static Commande NouvelleCommande(string numero = "C-001") =>
        new(numero, "lea@exemple.fr");

    [Fact]
    public void A1_Sans_abonne_le_statut_change()
    {
        var commande = NouvelleCommande();

        commande.ChangerStatut(Statut.Expediee);

        Assert.Equal(Statut.Expediee, commande.Statut);
    }

    [Fact]
    public void A1_Chaque_abonne_recoit_l_ancien_et_le_nouveau_statut()
    {
        var commande = NouvelleCommande();
        var premier = new Espion();
        var second = new Espion();
        commande.Abonner(premier);
        commande.Abonner(second);

        commande.ChangerStatut(Statut.Expediee);

        Assert.Equal([("C-001", Statut.EnPreparation, Statut.Expediee)], premier.Recus);
        Assert.Equal(premier.Recus, second.Recus);
    }

    [Fact]
    public void A1_Pas_de_notification_si_le_statut_ne_change_pas()
    {
        var commande = NouvelleCommande();
        var espion = new Espion();
        commande.Abonner(espion);

        commande.ChangerStatut(Statut.EnPreparation);

        Assert.Empty(espion.Recus);
    }

    [Fact]
    public void A1_Un_abonne_desabonne_n_est_plus_notifie()
    {
        var commande = NouvelleCommande();
        var espion = new Espion();
        commande.Abonner(espion);
        commande.ChangerStatut(Statut.Expediee);

        commande.Desabonner(espion);
        commande.ChangerStatut(Statut.Livree);

        Assert.Single(espion.Recus);
    }

    [Fact]
    public void A1_S_abonner_deux_fois_ne_donne_qu_une_notification()
    {
        var commande = NouvelleCommande();
        var espion = new Espion();
        commande.Abonner(espion);
        commande.Abonner(espion);

        commande.ChangerStatut(Statut.Expediee);

        Assert.Single(espion.Recus);
    }

    [Fact]
    public void A2_L_avis_client_previent_a_l_expedition_et_a_la_livraison()
    {
        var messagerie = new MessagerieEnMemoire();
        var commande = NouvelleCommande();
        commande.Abonner(new AvisClient(messagerie));

        commande.ChangerStatut(Statut.Expediee);
        commande.ChangerStatut(Statut.Livree);

        Assert.Equal(
            [
                ("lea@exemple.fr", "Votre commande C-001 est expédiée"),
                ("lea@exemple.fr", "Votre commande C-001 est livrée"),
            ],
            messagerie.Envoyes);
    }

    [Fact]
    public void A2_L_avis_client_previent_d_une_annulation_mais_pas_d_un_retour_en_preparation()
    {
        var messagerie = new MessagerieEnMemoire();
        var commande = NouvelleCommande();
        commande.Abonner(new AvisClient(messagerie));

        commande.ChangerStatut(Statut.Expediee);
        commande.ChangerStatut(Statut.EnPreparation);
        commande.ChangerStatut(Statut.Annulee);

        Assert.Equal(
            ["Votre commande C-001 est expédiée", "Votre commande C-001 est annulée"],
            messagerie.Envoyes.Select(e => e.Message));
    }

    [Fact]
    public void A2_Un_meme_journal_suit_plusieurs_commandes()
    {
        var journal = new JournalDeSuivi();
        var premiere = NouvelleCommande("C-001");
        var seconde = NouvelleCommande("C-002");
        premiere.Abonner(journal);
        seconde.Abonner(journal);

        premiere.ChangerStatut(Statut.Expediee);
        seconde.ChangerStatut(Statut.Annulee);

        Assert.Equal(
            ["C-001 : EnPreparation -> Expediee", "C-002 : EnPreparation -> Annulee"],
            journal.Lignes);
    }

    [Fact]
    public void A2_L_enquete_part_une_fois_et_se_desabonne_pendant_la_notification()
    {
        var messagerie = new MessagerieEnMemoire();
        var journal = new JournalDeSuivi();
        var commande = NouvelleCommande();
        commande.Abonner(new EnqueteSatisfaction(messagerie));
        commande.Abonner(journal);   // abonné APRÈS l'enquête

        commande.ChangerStatut(Statut.Livree);
        commande.ChangerStatut(Statut.Expediee);
        commande.ChangerStatut(Statut.Livree);

        Assert.Equal(
            [("lea@exemple.fr", "Donnez votre avis sur la commande C-001")],
            messagerie.Envoyes);
        Assert.Equal(3, journal.Lignes.Count);
    }

    [Fact]
    public void A3_Une_lambda_peut_s_abonner_a_l_evenement()
    {
        var commande = NouvelleCommande();
        var recus = new List<StatutModifieArgs>();
        commande.StatutModifie += (_, e) => recus.Add(e);

        commande.ChangerStatut(Statut.Expediee);
        commande.ChangerStatut(Statut.Expediee);

        Assert.Equal([new StatutModifieArgs(Statut.EnPreparation, Statut.Expediee)], recus);
    }
}

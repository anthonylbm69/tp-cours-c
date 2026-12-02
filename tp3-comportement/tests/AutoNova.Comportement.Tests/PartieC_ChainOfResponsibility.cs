namespace AutoNova.Comportement.Tests;

public class PartieC_ChainOfResponsibility
{
    private static readonly Dictionary<string, int> Stock = new()
    {
        ["Volt"] = 2,
        ["Lynx"] = 20,
    };

    /// <summary>Un contrôle espion, qui compte ses appels et refuse si on le lui demande.</summary>
    private sealed class ControleEspion(string? motif = null) : Controle
    {
        public int Appels { get; private set; }

        protected override string? MotifDeRefus(DemandeCommande demande)
        {
            Appels++;
            return motif;
        }
    }

    private static DemandeCommande Demande(
        string modele = "Lynx", int quantite = 1, decimal acompte = 2_000m, int remise = 0) =>
        new(modele, quantite, 18_900m * quantite, acompte * quantite, remise);

    [Fact]
    public void C1_Une_chaine_qui_laisse_tout_passer_accepte()
    {
        var chaine = new ControleEspion();
        chaine.Puis(new ControleEspion());

        var verdict = chaine.Verifier(Demande());

        Assert.Equal(new Verdict(true, "Commande acceptée"), verdict);
    }

    [Fact]
    public void C1_Le_premier_refus_arrete_la_chaine()
    {
        var premier = new ControleEspion();
        var refuse = new ControleEspion("Refusé par le deuxième");
        var dernier = new ControleEspion();
        premier.Puis(refuse).Puis(dernier);

        var verdict = premier.Verifier(Demande());

        Assert.Equal(new Verdict(false, "Refusé par le deuxième"), verdict);
        Assert.Equal(1, premier.Appels);
        Assert.Equal(1, refuse.Appels);
        Assert.Equal(0, dernier.Appels);
    }

    [Fact]
    public void C2_Le_stock_refuse_une_quantite_trop_grande()
    {
        var verdict = new ControleStock(Stock).Verifier(Demande("Volt", quantite: 3));

        Assert.Equal(Verdict.Refus("Stock insuffisant pour Volt (2 disponibles)"), verdict);
    }

    [Fact]
    public void C2_Un_modele_inconnu_n_a_aucun_stock()
    {
        var verdict = new ControleStock(Stock).Verifier(Demande("Zip"));

        Assert.Equal(Verdict.Refus("Stock insuffisant pour Zip (0 disponibles)"), verdict);
    }

    [Theory]
    [InlineData(1_890, true)]
    [InlineData(1_889.99, false)]
    public void C2_L_acompte_doit_atteindre_10_pour_cent(decimal acompte, bool accepte)
    {
        var verdict = new ControleAcompte().Verifier(Demande(acompte: acompte));

        Assert.Equal(accepte, verdict.Acceptee);
        if (!accepte)
            Assert.Equal("Acompte insuffisant : 10 % minimum", verdict.Motif);
    }

    [Theory]
    [InlineData(10, 1, null)]
    [InlineData(15, 1, "Remise de 15 % réservée aux flottes de 5 véhicules")]
    [InlineData(15, 5, null)]
    [InlineData(25, 8, "Remise de 25 % refusée")]
    public void C2_Les_remises_dependent_de_la_quantite(int remise, int quantite, string? motif)
    {
        var verdict = new ControleRemise().Verifier(Demande(quantite: quantite, remise: remise));

        Assert.Equal(motif ?? "Commande acceptée", verdict.Motif);
    }

    [Fact]
    public void C3_La_chaine_standard_accepte_une_commande_correcte()
    {
        var verdict = ChaineDeControles.Standard(Stock).Verifier(Demande(quantite: 6, remise: 12));

        Assert.True(verdict.Acceptee);
    }

    [Fact]
    public void C3_La_chaine_standard_signale_le_premier_probleme_dans_l_ordre()
    {
        // Trois problèmes : stock, acompte et remise. Le stock est contrôlé en premier.
        var demande = Demande("Volt", quantite: 3, acompte: 0m, remise: 30);

        var verdict = ChaineDeControles.Standard(Stock).Verifier(demande);

        Assert.Equal("Stock insuffisant pour Volt (2 disponibles)", verdict.Motif);
    }
}

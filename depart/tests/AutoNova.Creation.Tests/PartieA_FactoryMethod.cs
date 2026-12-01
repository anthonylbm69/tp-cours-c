using System.Reflection;

namespace AutoNova.Creation.Tests;

public class PartieA_FactoryMethod
{
    private const decimal PrixAsterETtc = 29_880m;

    [Fact]
    public void A1_Conseiller_declare_une_methode_de_fabrique_abstraite_et_protegee()
    {
        var fabriques = typeof(Conseiller)
            .GetMethods(BindingFlags.Instance | BindingFlags.NonPublic)
            .Where(m => m.IsAbstract && m.IsFamily && m.ReturnType == typeof(IFinancement));

        Assert.Single(fabriques);
    }

    [Fact]
    public void A1_Proposer_n_est_pas_redefinissable()
    {
        var proposer = typeof(Conseiller).GetMethod(nameof(Conseiller.Proposer))!;

        Assert.False(proposer.IsVirtual);
    }

    [Fact]
    public void A2_Un_particulier_paie_comptant()
    {
        var proposition = new ConseillerParticulier().Proposer("Léa Martin", PrixAsterETtc);

        Assert.Equal(new Proposition("Léa Martin", "Comptant", 0, 0m, 29_880m), proposition);
    }

    [Fact]
    public void A2_Une_societe_obtient_un_credit_sur_48_mois_au_taux_des_parametres()
    {
        var proposition = new ConseillerSociete(new ParametresVente()).Proposer("Transports Rhône", PrixAsterETtc);

        Assert.Equal(new Proposition("Transports Rhône", "Crédit 48 mois", 48, 744.51m, 35_736.48m), proposition);
    }

    private sealed class CreditGratuit : IParametresVente
    {
        public decimal TauxTva => 0.20m;
        public decimal TauxCreditSociete => 0m;
    }

    [Fact]
    public void A2_Le_taux_du_credit_vient_des_parametres_recus()
    {
        var proposition = new ConseillerSociete(new CreditGratuit()).Proposer("Transports Rhône", 4_800m);

        Assert.Equal(100m, proposition.Mensualite);
        Assert.Equal(4_800m, proposition.CoutTotal);
    }

    [Fact]
    public void A3_La_LOA_coute_36_loyers_plus_l_option_d_achat()
    {
        var loa = new LocationAvecOptionAchat();

        Assert.Equal("LOA 36 mois", loa.Nom);
        Assert.Equal(36, loa.DureeMois);
        Assert.Equal(657.36m, loa.Mensualite(PrixAsterETtc));
        Assert.Equal(35_616.96m, loa.CoutTotal(PrixAsterETtc));
    }

    [Fact]
    public void A3_Le_conseiller_LOA_propose_une_LOA()
    {
        var proposition = new ConseillerLoa().Proposer("Léa Martin", PrixAsterETtc);

        Assert.Equal(new Proposition("Léa Martin", "LOA 36 mois", 36, 657.36m, 35_616.96m), proposition);
    }

    [Fact]
    public void A4_Le_code_client_ne_depend_que_du_createur_abstrait()
    {
        List<Conseiller> conseillers = [new ConseillerParticulier(), new ConseillerSociete(new ParametresVente()), new ConseillerLoa()];

        var financements = conseillers.Select(c => c.Proposer("Client", PrixAsterETtc).Financement);

        Assert.Equal(["Comptant", "Crédit 48 mois", "LOA 36 mois"], financements);
    }
}

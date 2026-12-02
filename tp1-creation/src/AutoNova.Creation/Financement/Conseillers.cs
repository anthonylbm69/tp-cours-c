using AutoNova.Creation.Parametres;

namespace AutoNova.Creation.Financement;

public record Proposition(string Client, string Financement, int DureeMois, decimal Mensualite, decimal CoutTotal);

// Partie A.1 : le créateur
public abstract class Conseiller
{
    // Écrite une seule fois, non virtuelle : seules les sous-classes choisissent le financement
    public Proposition Proposer(string client, decimal montantTtc)
    {
        var financement = CreerFinancement();
        return new Proposition(client, financement.Nom, financement.DureeMois,
            financement.Mensualite(montantTtc), financement.CoutTotal(montantTtc));
    }

    // La méthode de fabrique
    protected abstract IFinancement CreerFinancement();
}

// Partie A.2 : les créateurs concrets
public class ConseillerParticulier : Conseiller
{
    protected override IFinancement CreerFinancement() => new PaiementComptant();
}

public class ConseillerSociete(IParametresVente parametres) : Conseiller
{
    protected override IFinancement CreerFinancement() => new CreditClassique(parametres.TauxCreditSociete, 48);
}

// Partie A.3
public class ConseillerLoa : Conseiller
{
    protected override IFinancement CreerFinancement() => new LocationAvecOptionAchat();
}

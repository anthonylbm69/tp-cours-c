namespace AutoNova.Comportement.Suivi;

// Partie A.2 : les observateurs concrets

public class AvisClient(IMessagerie messagerie) : IObservateurCommande
{
    private static readonly Dictionary<Statut, string> Libelles = new()
    {
        [Statut.Expediee] = "expédiée",
        [Statut.Livree] = "livrée",
        [Statut.Annulee] = "annulée",
    };

    public void StatutModifie(Commande commande, Statut ancien, Statut nouveau)
    {
        // Rien pour un retour en préparation
        if (Libelles.TryGetValue(nouveau, out var libelle))
            messagerie.Envoyer(commande.EmailClient, $"Votre commande {commande.Numero} est {libelle}");
    }
}

public class JournalDeSuivi : IObservateurCommande
{
    public List<string> Lignes { get; } = [];

    public void StatutModifie(Commande commande, Statut ancien, Statut nouveau) =>
        Lignes.Add($"{commande.Numero} : {ancien} -> {nouveau}");
}

public class EnqueteSatisfaction(IMessagerie messagerie) : IObservateurCommande
{
    public void StatutModifie(Commande commande, Statut ancien, Statut nouveau)
    {
        if (nouveau != Statut.Livree) return;
        messagerie.Envoyer(commande.EmailClient, $"Donnez votre avis sur la commande {commande.Numero}");
        commande.Desabonner(this);   // une seule enquête par commande
    }
}

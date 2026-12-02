namespace AutoNova.Comportement.Configurateur;

// Partie B.2 : l'invocateur
public class Historique
{
    private readonly Stack<ICommande> _faites = new();
    private readonly Stack<ICommande> _annulees = new();

    public bool PeutAnnuler => _faites.Count > 0;
    public bool PeutRetablir => _annulees.Count > 0;

    /// <summary>Libellés des commandes faites, de la plus ancienne à la plus récente.</summary>
    public IEnumerable<string> Libelles => _faites.Reverse().Select(c => c.Libelle);

    public void Executer(ICommande commande)
    {
        commande.Executer();   // si elle lève une exception, elle n'est pas gardée
        _faites.Push(commande);
        _annulees.Clear();     // une nouvelle action efface les « rétablir »
    }

    /// <summary>Annule la dernière commande faite ; false s'il n'y en a aucune.</summary>
    public bool Annuler()
    {
        if (!_faites.TryPop(out var commande)) return false;
        commande.Annuler();
        _annulees.Push(commande);
        return true;
    }

    /// <summary>Rejoue la dernière commande annulée ; false s'il n'y en a aucune.</summary>
    public bool Retablir()
    {
        if (!_annulees.TryPop(out var commande)) return false;
        commande.Executer();
        _faites.Push(commande);
        return true;
    }
}

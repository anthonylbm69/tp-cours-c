namespace AutoNova.Comportement.Suivi;

public enum Statut { EnPreparation, Expediee, Livree, Annulee }

/// <summary>L'observateur : ce qui veut être prévenu d'un changement de statut.</summary>
public interface IObservateurCommande
{
    void StatutModifie(Commande commande, Statut ancien, Statut nouveau);
}

public record StatutModifieArgs(Statut Ancien, Statut Nouveau);

// Partie A.1 : le sujet
public class Commande(string numero, string emailClient)
{
    private readonly List<IObservateurCommande> _observateurs = [];

    public string Numero => numero;
    public string EmailClient => emailClient;
    public Statut Statut { get; private set; } = Statut.EnPreparation;

    // Partie A.3
    public event EventHandler<StatutModifieArgs>? StatutModifie;

    public void Abonner(IObservateurCommande observateur)
    {
        if (!_observateurs.Contains(observateur))
            _observateurs.Add(observateur);
    }

    public void Desabonner(IObservateurCommande observateur) => _observateurs.Remove(observateur);

    public void ChangerStatut(Statut nouveau)
    {
        if (nouveau == Statut) return;
        var ancien = Statut;
        Statut = nouveau;

        // Une copie de la liste : un observateur peut se désabonner pendant la notification
        foreach (var observateur in _observateurs.ToList())
            observateur.StatutModifie(this, ancien, nouveau);

        StatutModifie?.Invoke(this, new StatutModifieArgs(ancien, nouveau));
    }
}

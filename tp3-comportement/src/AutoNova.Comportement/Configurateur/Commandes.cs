namespace AutoNova.Comportement.Configurateur;

/// <summary>La commande (fournie).</summary>
public interface ICommande
{
    string Libelle { get; }
    void Executer();
    void Annuler();
}

// Partie B.1 : les commandes concrètes

public class AjouterOption(Configuration config, string option) : ICommande
{
    public string Libelle => $"Ajouter {option}";

    public void Executer()
    {
        if (config.Contient(option))
            throw new InvalidOperationException($"L'option {option} est déjà présente.");
        config.Ajouter(option);
    }

    // L'inverse d'un ajout se déduit : pas besoin de mémoriser quoi que ce soit
    public void Annuler() => config.Retirer(option);
}

public class RetirerOption(Configuration config, string option) : ICommande
{
    private int _position;   // de quoi remettre l'option à sa place

    public string Libelle => $"Retirer {option}";

    public void Executer()
    {
        _position = config.PositionDe(option);
        if (_position < 0)
            throw new InvalidOperationException($"L'option {option} est absente.");
        config.Retirer(option);
    }

    public void Annuler() => config.Inserer(_position, option);
}

public class ChangerCouleur(Configuration config, string couleur) : ICommande
{
    private string _ancienne = "";   // de quoi annuler plus tard

    public string Libelle => $"Couleur {couleur}";
    public void Executer() => (_ancienne, config.Couleur) = (config.Couleur, couleur);
    public void Annuler() => config.Couleur = _ancienne;
}

// Partie B.3 : la macro-commande (Command + Composite)
public class MacroCommande(string libelle, params ICommande[] commandes) : ICommande
{
    public string Libelle => libelle;

    public void Executer()
    {
        var faites = new Stack<ICommande>();
        try
        {
            foreach (var commande in commandes)
            {
                commande.Executer();
                faites.Push(commande);
            }
        }
        catch
        {
            // Tout ou rien : on défait ce qui a été fait, puis on relance
            while (faites.TryPop(out var commande))
                commande.Annuler();
            throw;
        }
    }

    public void Annuler()
    {
        foreach (var commande in commandes.Reverse())
            commande.Annuler();
    }
}

// Bonus : Command + Memento
public class Reinitialiser(Configuration config) : ICommande
{
    private IInstantane? _avant;

    public string Libelle => "Réinitialiser";

    public void Executer()
    {
        _avant = config.Sauvegarder();   // l'inverse ne se calcule pas : on garde tout l'état
        config.Couleur = "blanc";
        config.ViderOptions();
    }

    public void Annuler()
    {
        if (_avant is not null)
            config.Restaurer(_avant);
    }
}

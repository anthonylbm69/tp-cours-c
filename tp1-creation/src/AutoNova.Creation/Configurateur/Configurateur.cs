using AutoNova.Creation.Domaine;
using AutoNova.Creation.Parametres;

namespace AutoNova.Creation.Configurateur;

/// <summary>Les étapes de configuration d'un véhicule (le Builder). TResultat : ce que produit le builder.</summary>
public interface IConfigurateur<out TResultat>
{
    void PourModele(Modele modele);
    void EnCouleur(string couleur);
    void AvecOption(Option option);
    TResultat Resultat();
}

public sealed record Configuration(Modele Modele, string Couleur, IReadOnlyList<Option> Options,
    decimal PrixHt, decimal PrixTtc);

// Partie B.1 : le builder qui produit une Configuration validée et chiffrée
public class ConfigurationBuilder(IParametresVente parametres) : IConfigurateur<Configuration>
{
    private Modele? _modele;
    private string _couleur = "blanc";
    private readonly List<Option> _options = [];

    public void PourModele(Modele modele) => _modele = modele;
    public void EnCouleur(string couleur) => _couleur = couleur;

    public void AvecOption(Option option)
    {
        if (!_options.Contains(option))
            _options.Add(option);
    }

    public Configuration Resultat()
    {
        if (_modele is null)
            throw new InvalidOperationException("Aucun modèle n'a été choisi.");

        var incompatible = _options.FirstOrDefault(o => o.ReserveeA is { } type && type != _modele.Type);
        if (incompatible is not null)
            throw new InvalidOperationException(
                $"L'option « {incompatible.Libelle} » n'est pas disponible pour le modèle {_modele.Nom}.");

        var prixHt = _modele.PrixHt + _options.Sum(o => o.PrixHt);
        var prixTtc = Math.Round(prixHt * (1 + parametres.TauxTva), 2);

        // Copie de la liste : la configuration produite ne dépend plus de l'état du builder
        return new Configuration(_modele, _couleur, _options.ToList(), prixHt, prixTtc);
    }
}

// Partie B.3 : un second builder, autre représentation des mêmes étapes
public class FicheTexteBuilder : IConfigurateur<string>
{
    private Modele? _modele;
    private string _couleur = "blanc";
    private readonly List<Option> _options = [];

    public void PourModele(Modele modele) => _modele = modele;
    public void EnCouleur(string couleur) => _couleur = couleur;

    public void AvecOption(Option option)
    {
        if (!_options.Contains(option))
            _options.Add(option);
    }

    public string Resultat()
    {
        if (_modele is null)
            throw new InvalidOperationException("Aucun modèle n'a été choisi.");

        var lignes = new List<string> { $"{_modele.Nom} · {_couleur}" };
        lignes.AddRange(_options.Select(o => $"+ {o.Libelle}"));
        return string.Join("\n", lignes);
    }
}

// Partie B.2 : le directeur
public class Packs
{
    public TResultat Famille<TResultat>(IConfigurateur<TResultat> configurateur, Modele modele)
    {
        configurateur.PourModele(modele);
        configurateur.EnCouleur("gris");
        configurateur.AvecOption(Catalogue.Gps);
        configurateur.AvecOption(Catalogue.Attelage);
        return configurateur.Resultat();
    }

    public TResultat Urbain<TResultat>(IConfigurateur<TResultat> configurateur, Modele modele)
    {
        configurateur.PourModele(modele);
        configurateur.EnCouleur("blanc");
        configurateur.AvecOption(Catalogue.Gps);
        configurateur.AvecOption(Catalogue.TopCase);
        return configurateur.Resultat();
    }
}

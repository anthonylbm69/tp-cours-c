using System.Globalization;
using AutoNova.Creation.Domaine;
using AutoNova.Creation.Parametres;

namespace AutoNova.Creation.Marches;

// Bonus : Abstract Factory. Un marché crée une famille de produits cohérents.

/// <summary>Produit : le format d'affichage d'un prix.</summary>
public interface IFormatPrix
{
    string Formater(decimal prix);
}

/// <summary>La fabrique abstraite : une méthode de création par produit de la famille.</summary>
public interface IMarche
{
    IParametresVente CreerParametresVente();
    IFormatPrix CreerFormatPrix();
}

// Famille France
public class FormatPrixEuro : IFormatPrix
{
    public string Formater(decimal prix) => prix.ToString("0.00", CultureInfo.GetCultureInfo("fr-FR")) + " €";
}

public class MarcheFrance : IMarche
{
    public IParametresVente CreerParametresVente() => new ParametresVente();
    public IFormatPrix CreerFormatPrix() => new FormatPrixEuro();
}

// Famille Suisse
public class ParametresVenteSuisse : IParametresVente
{
    public decimal TauxTva => 0.081m;
    public decimal TauxCreditSociete => 0.049m;
}

public class FormatPrixFranc : IFormatPrix
{
    public string Formater(decimal prix) => "CHF " + prix.ToString("0.00", CultureInfo.InvariantCulture);
}

public class MarcheSuisse : IMarche
{
    public IParametresVente CreerParametresVente() => new ParametresVenteSuisse();
    public IFormatPrix CreerFormatPrix() => new FormatPrixFranc();
}

// Le client : ne connaît que IMarche, jamais un marché concret
public class Vitrine(IMarche marche)
{
    private readonly IParametresVente _parametres = marche.CreerParametresVente();
    private readonly IFormatPrix _format = marche.CreerFormatPrix();

    public string PrixAffiche(Modele modele) =>
        _format.Formater(Math.Round(modele.PrixHt * (1 + _parametres.TauxTva), 2));
}

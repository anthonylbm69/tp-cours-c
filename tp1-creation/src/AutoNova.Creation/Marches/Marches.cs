using AutoNova.Creation.Domaine;
using AutoNova.Creation.Parametres;

namespace AutoNova.Creation.Marches;

// Bonus : Abstract Factory. Un marché fabrique une famille d'objets cohérents.
public interface IMarche
{
    IParametresVente CreerParametres();
    IFormatPrix CreerFormat();
}

public interface IFormatPrix
{
    string Formater(decimal prix);
}

// Famille France
public class FormatEuro : IFormatPrix
{
    public string Formater(decimal prix) => prix.ToString("0.00").Replace('.', ',') + " €";
}

public class MarcheFrance : IMarche
{
    public IParametresVente CreerParametres() => new ParametresVente();
    public IFormatPrix CreerFormat() => new FormatEuro();
}

// Famille Suisse
public class ParametresVenteSuisse : IParametresVente
{
    public decimal TauxTva => 0.081m;
    public decimal TauxCreditSociete => 0.049m;
}

public class FormatFranc : IFormatPrix
{
    public string Formater(decimal prix) => "CHF " + prix.ToString("0.00").Replace(',', '.');
}

public class MarcheSuisse : IMarche
{
    public IParametresVente CreerParametres() => new ParametresVenteSuisse();
    public IFormatPrix CreerFormat() => new FormatFranc();
}

public class Vitrine(IMarche marche)
{
    public string PrixAffiche(Modele modele)
    {
        var parametres = marche.CreerParametres();
        var format = marche.CreerFormat();
        var prixTtc = Math.Round(modele.PrixHt * (1 + parametres.TauxTva), 2);
        return format.Formater(prixTtc);
    }
}

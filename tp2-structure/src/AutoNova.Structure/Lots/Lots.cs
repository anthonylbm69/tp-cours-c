using AutoNova.Structure.Options;

namespace AutoNova.Structure.Lots;

/// <summary>Le composant : ce qu'on peut mettre dans une commande d'entreprise.</summary>
public interface IElementVendable
{
    string Nom { get; }
    decimal PrixHt { get; }
    int NombreVehicules { get; }
    IEnumerable<string> Lignes(int niveau = 0);

    /// <summary>Vrai si cet élément est <paramref name="element"/> ou le contient, à n'importe quelle profondeur.</summary>
    bool Contient(IElementVendable element);
}

// Partie C.1 : la feuille (elle enveloppe un véhicule, éventuellement décoré d'options)
public class VehiculeVendu(IVehicule vehicule) : IElementVendable
{
    public string Nom => vehicule.Description;
    public decimal PrixHt => vehicule.PrixHt;
    public int NombreVehicules => 1;

    public IEnumerable<string> Lignes(int niveau = 0) => [$"{Indentation(niveau)}{Nom} : {PrixHt} €"];

    public bool Contient(IElementVendable element) => ReferenceEquals(this, element);

    internal static string Indentation(int niveau) => new(' ', 2 * niveau);
}

// Partie C.2 : le composite
public class Lot(string nom) : IElementVendable
{
    private readonly List<IElementVendable> _elements = [];

    public string Nom => nom;

    public IReadOnlyList<IElementVendable> Elements => _elements;

    public Lot Ajouter(IElementVendable element)
    {
        // C.4 : ajouter un élément qui me contient déjà créerait un cycle
        if (element.Contient(this))
            throw new InvalidOperationException($"Le lot {Nom} ne peut pas se contenir lui-même.");
        _elements.Add(element);
        return this;
    }

    public Lot Ajouter(IVehicule vehicule) => Ajouter(new VehiculeVendu(vehicule));

    // Le lot délègue à ses enfants, qu'ils soient des véhicules ou d'autres lots
    public decimal PrixHt => _elements.Sum(e => e.PrixHt);

    public int NombreVehicules => _elements.Sum(e => e.NombreVehicules);

    public bool Contient(IElementVendable element) =>
        ReferenceEquals(this, element) || _elements.Any(e => e.Contient(element));

    // Partie C.3
    public IEnumerable<string> Lignes(int niveau = 0) =>
        _elements
            .SelectMany(e => e.Lignes(niveau + 1))
            .Prepend($"{VehiculeVendu.Indentation(niveau)}{Nom} ({NombreVehicules} véhicules) : {PrixHt} €");
}

namespace AutoNova.Structure.Tarifs;

public interface IServiceTarifs
{
    decimal PrixDuJour(string modele);
}

/// <summary>Le sujet réel : le service distant du constructeur, lent et facturé à l'appel.</summary>
public class ServiceTarifsConstructeur : IServiceTarifs
{
    public int NombreAppels { get; private set; }

    public decimal PrixDuJour(string modele)
    {
        NombreAppels++;
        return modele switch
        {
            "Aster E" => 24_900m,
            "Volt" => 31_500m,
            "Lynx" => 18_900m,
            _ => throw new KeyNotFoundException(modele),
        };
    }
}

// Bonus : le proxy cache
public class ProxyTarifsEnCache(IServiceTarifs reel, TimeProvider horloge) : IServiceTarifs
{
    public static readonly TimeSpan Validite = TimeSpan.FromHours(1);

    private readonly Dictionary<string, (decimal Prix, DateTimeOffset Le)> _cache = [];

    // Même interface que le sujet réel : le client ne voit pas la différence
    public decimal PrixDuJour(string modele)
    {
        var maintenant = horloge.GetUtcNow();   // l'heure vient uniquement de l'horloge reçue
        if (_cache.TryGetValue(modele, out var entree) && maintenant - entree.Le < Validite)
            return entree.Prix;                 // pas d'appel au service

        var prix = reel.PrixDuJour(modele);     // délègue au sujet réel
        _cache[modele] = (prix, maintenant);
        return prix;
    }
}

namespace AutoNova.Creation.Parametres;

// Partie C.1 : Singleton thread-safe grâce à Lazy<T> ; sealed empêche l'héritage
public sealed class ParametresVenteGlobaux : IParametresVente
{
    private static int _nombreInstancesCreees;

    // Version naïve (8 instances créées par 8 threads, voir REPONSES.md) :
    // private static ParametresVenteGlobaux? _instance;
    // public static ParametresVenteGlobaux Instance => _instance ??= new ParametresVenteGlobaux();

    private static readonly Lazy<ParametresVenteGlobaux> _instance =
        new(() => new ParametresVenteGlobaux());   // thread-safe par défaut

    public static ParametresVenteGlobaux Instance => _instance.Value;

    /// <summary>Compteur de diagnostic, utilisé par les tests. Ne pas modifier.</summary>
    public static int NombreInstancesCreees => _nombreInstancesCreees;

    private ParametresVenteGlobaux()
    {
        Thread.Sleep(50);   // simule le chargement des paramètres depuis la base de données
        Interlocked.Increment(ref _nombreInstancesCreees);
    }

    public decimal TauxTva => 0.20m;
    public decimal TauxCreditSociete => 0.049m;
}

namespace AutoNova.Creation.Parametres;

/// <summary>Les paramètres commerciaux, identiques pour toute l'application.</summary>
public interface IParametresVente
{
    decimal TauxTva { get; }
    decimal TauxCreditSociete { get; }
}

/// <summary>Une classe ordinaire : c'est le conteneur d'injection qui garantit l'instance unique.</summary>
public class ParametresVente : IParametresVente
{
    public decimal TauxTva => 0.20m;
    public decimal TauxCreditSociete => 0.049m;
}

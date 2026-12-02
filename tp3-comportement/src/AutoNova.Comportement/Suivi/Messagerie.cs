namespace AutoNova.Comportement.Suivi;

/// <summary>Envoi de messages aux clients (fourni, ne pas modifier).</summary>
public interface IMessagerie
{
    void Envoyer(string destinataire, string message);
}

/// <summary>Messagerie de test : garde les messages au lieu de les envoyer (fournie).</summary>
public class MessagerieEnMemoire : IMessagerie
{
    public List<(string Destinataire, string Message)> Envoyes { get; } = [];

    public void Envoyer(string destinataire, string message) =>
        Envoyes.Add((destinataire, message));
}

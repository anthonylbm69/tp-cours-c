# TP 3 · Réponses

Binôme : Anthony et Nayir

## Partie A · Observer

1. Diagramme de classes et participants :

```mermaid
classDiagram
  class Commande {
    -observateurs List~IObservateurCommande~
    +Numero string
    +Statut Statut
    +event StatutModifie
    +Abonner(observateur)
    +Desabonner(observateur)
    +ChangerStatut(nouveau)
  }
  class IObservateurCommande {
    <<interface>>
    +StatutModifie(commande, ancien, nouveau)
  }
  class IMessagerie { <<interface>> }
  Commande --> IObservateurCommande : notifie
  IObservateurCommande <|.. AvisClient
  IObservateurCommande <|.. JournalDeSuivi
  IObservateurCommande <|.. EnqueteSatisfaction
  AvisClient --> IMessagerie
  EnqueteSatisfaction --> IMessagerie
  EnqueteSatisfaction ..> Commande : se désabonne
```

| Participant | Classe(s) |
|---|---|
| Subject | `Commande` |
| Observer | `IObservateurCommande` |
| ConcreteObserver | `AvisClient`, `JournalDeSuivi`, `EnqueteSatisfaction` |

2. À la livraison, l'enquête se désabonne de la commande pendant que celle-ci parcourt sa liste d'observateurs. Modifier une `List<T>` pendant un `foreach` sur cette même liste lève une `InvalidOperationException` (« Collection was modified »). Le journal, abonné après l'enquête, n'aurait alors jamais été notifié. Je l'ai évité en parcourant une **copie** de la liste (`_observateurs.ToList()`) : l'enquête peut se retirer de la liste originale sans perturber la boucle en cours.

3. L'interface `IObservateurCommande` rend le contrat explicite et nommé. Elle convient à des observateurs qui ont un état ou des dépendances (`JournalDeSuivi` garde ses lignes, `AvisClient` reçoit une messagerie), qu'on teste et réutilise comme des classes à part entière. L'événement `StatutModifie` est l'Observer intégré au langage : aucune classe à écrire, une simple lambda s'abonne avec `+=` et se désabonne avec `-=`. C'est plus léger pour une réaction ponctuelle.

## Partie B · Command

4.

| Participant | Classe(s) |
|---|---|
| Command | `ICommande` |
| ConcreteCommand | `AjouterOption`, `RetirerOption`, `ChangerCouleur`, `MacroCommande`, `Reinitialiser` |
| Invoker | `Historique` |
| Receiver | `Configuration` |

5. Pour annuler, une commande doit pouvoir remettre l'état d'avant. L'inverse d'un ajout se déduit tout seul : on retire l'option, il n'y a rien à mémoriser. En revanche, après `ChangerCouleur`, l'ancienne couleur est perdue si on ne la garde pas dans un champ. Après `RetirerOption`, il faut se souvenir de la position de l'option, sinon l'annulation la remettrait à la fin de la liste et non à sa place.

6. `MacroCommande` combine **Command** et **Composite** : c'est une commande composée d'autres commandes, et l'historique la traite exactement comme une commande simple (un seul Ctrl+Z annule tout le pack Famille). L'annulation se fait dans l'ordre inverse parce que chaque commande a été exécutée sur l'état laissé par la précédente. Il faut donc défaire comme une pile, la dernière faite en premier. Avec deux changements de couleur (rouge puis noir), annuler dans l'ordre direct remettrait d'abord « blanc », puis « rouge », et la configuration finirait en rouge au lieu de blanc.

## Partie C · Chain of Responsibility

7. Chaque règle est isolée dans sa propre classe : elle a une seule responsabilité et se teste seule (le test espion vérifie qu'un maillon n'est même pas appelé après un refus). La chaîne se compose à l'exécution : on ajoute, retire ou réordonne des contrôles sans modifier les autres maillons ni le code appelant (principe ouvert/fermé). Avec trois `if` dans une seule méthode, chaque nouvelle règle obligerait à modifier et retester cette méthode, qui grossirait sans fin.

8. J'écris une nouvelle classe `ControleSolvabilite : Controle` avec son `MotifDeRefus`. Puis je la place en tête de la chaîne dans `ChaineDeControles.Standard` : `solvabilite.Puis(stock).Puis(acompte).Puis(remise)`, en renvoyant `solvabilite` comme premier maillon. Aucun contrôle existant n'est modifié.

9. Les deux enchaînent des objets de même type, mais avec des intentions opposées. La chaîne de contrôles cherche **qui** traite la demande : elle s'arrête au premier refus, et les maillons suivants ne sont pas appelés. `MacroCommande` exécute **toutes** ses commandes, regroupées pour former une seule action annulable (tout ou rien). La chaîne découple l'émetteur du récepteur ; la macro regroupe des actions.

## Bonus · Memento

10. On mémorise une seule valeur quand l'inverse de l'opération se calcule à partir de peu d'informations : pour `ChangerCouleur`, l'ancienne couleur suffit. C'est l'approche Command, économe en mémoire. On mémorise tout l'état (Memento) quand l'opération détruit trop d'informations pour être inversée : `Reinitialiser` efface la couleur et toutes les options, on ne peut pas les deviner. C'est plus simple à écrire et toujours correct, mais plus coûteux en mémoire si l'état est gros ou les sauvegardes fréquentes. Ici les deux se combinent : la commande `Reinitialiser` utilise un memento.

# TP 1 · Réponses

Binôme : Anthony et Nayir

## Partie A · Factory Method

1. Diagramme de classes et participants :

```mermaid
classDiagram
  class Conseiller {
    <<abstract>>
    +Proposer(client, montantTtc) Proposition
    #CreerFinancement()* IFinancement
  }
  class ConseillerParticulier { #CreerFinancement() IFinancement }
  class ConseillerSociete { #CreerFinancement() IFinancement }
  class ConseillerLoa { #CreerFinancement() IFinancement }
  class IFinancement {
    <<interface>>
    +Nom string
    +DureeMois int
    +Mensualite(montantTtc) decimal
    +CoutTotal(montantTtc) decimal
  }
  class PaiementComptant
  class CreditClassique
  class LocationAvecOptionAchat
  class IParametresVente { <<interface>> }

  Conseiller <|-- ConseillerParticulier
  Conseiller <|-- ConseillerSociete
  Conseiller <|-- ConseillerLoa
  IFinancement <|.. PaiementComptant
  IFinancement <|.. CreditClassique
  IFinancement <|.. LocationAvecOptionAchat
  Conseiller ..> IFinancement : utilise
  ConseillerParticulier ..> PaiementComptant : crée
  ConseillerSociete ..> CreditClassique : crée
  ConseillerLoa ..> LocationAvecOptionAchat : crée
  ConseillerSociete --> IParametresVente
```

| Participant | Classe(s) |
|---|---|
| Creator | `Conseiller` (déclare `CreerFinancement()` et l'utilise dans `Proposer`) |
| ConcreteCreator | `ConseillerParticulier`, `ConseillerSociete`, `ConseillerLoa` |
| Product | `IFinancement` |
| ConcreteProduct | `PaiementComptant`, `CreditClassique`, `LocationAvecOptionAchat` |

2. Pour ajouter la LOA, j'ai seulement ajouté du code : la classe `LocationAvecOptionAchat` dans `Financements.cs` et la classe `ConseillerLoa` dans `Conseillers.cs`. Aucune ligne existante de `Conseiller`, de `Proposer` ni des autres conseillers n'a changé. Cela illustre le principe ouvert/fermé (Open/Closed, le « O » de SOLID) : le code est ouvert à l'extension (un nouveau couple créateur/produit) mais fermé à la modification.

3. `CreerFinancement()` est un détail d'implémentation interne au créateur. Elle n'est appelée que par `Proposer` et redéfinie par les sous-classes, ce qui est exactement ce que permet `protected`. Si elle était `public`, un client pourrait l'appeler directement, contourner `Proposer` et dépendre de la façon dont le financement est fabriqué. Le contrat public du conseiller doit rester « je fais une proposition », pas « je fabrique un financement » (encapsulation, et le client ne dépend que de ce dont il a besoin).

## Partie B · Builder

4.

| Participant | Classe(s) |
|---|---|
| Builder | `IConfigurateur<TResultat>` |
| ConcreteBuilder | `ConfigurationBuilder`, `FicheTexteBuilder` |
| Director | `Packs` |
| Product | `Configuration` (pour `ConfigurationBuilder`) et `string` (la fiche texte, pour `FicheTexteBuilder`) |

5. Rien. `Packs` ne dépend que de l'interface `IConfigurateur<TResultat>` : ses méthodes sont génériques et ne connaissent que l'ordre des étapes (modèle, couleur, options), pas le format produit. Il suffit donc de lui passer un autre builder concret (`FicheTexteBuilder`) pour obtenir une autre représentation à partir du même processus de construction. C'est le but du pattern : l'ordre des étapes est écrit une seule fois, changer de format revient à changer de builder.

6. C'est `ConfigurationBuilder` qui le refuse : dans `Resultat()`, il détecte que l'option `Attelage` est réservée aux automobiles alors que le Zip est un scooter, et lève une `InvalidOperationException`. Ce n'est pas au directeur de le faire, car son rôle se limite à enchaîner les étapes. La validation est une règle de construction du produit `Configuration` : elle doit vivre dans le builder qui le produit. Sinon, il faudrait la dupliquer dans chaque directeur (ou dans chaque pack), et une construction faite sans directeur, en appelant le builder à la main, ne serait plus validée. D'ailleurs, `FicheTexteBuilder` n'a pas besoin de cette règle : chaque builder décide de ce qui est valide pour sa représentation.

## Partie C · Singleton

Version naïve : nombre d'instances créées, et explication :

Avec la version naïve (`_instance ??= new ParametresVenteGlobaux()`), le test des huit threads a obtenu **8 instances différentes** (le test a échoué de la même façon sur trois exécutions). L'opération `??=` n'est pas atomique : elle lit `_instance`, la compare à `null`, puis appelle le constructeur et affecte le résultat. Les huit threads démarrent en même temps, lisent tous `_instance == null` avant qu'aucun n'ait fini, et chacun crée sa propre instance. Le `Thread.Sleep(50)` du constructeur élargit cette fenêtre de course, ce qui rend le problème systématique. Avec `Lazy<T>` (mode `ExecutionAndPublication` par défaut), un seul thread exécute la fabrique et les autres attendent puis reçoivent la même valeur : une seule instance est créée. La classe est aussi `sealed` et son constructeur `private`.

7. Un builder a un état mutable (modèle, couleur, options en cours). Enregistré comme singleton, il serait partagé par toute l'application. Deux requêtes simultanées mélangeraient leurs options, et une configuration commencée par l'une serait polluée par les étapes de l'autre (sans compter les problèmes de concurrence sur la `List`). Il faut donc un builder neuf à chaque construction (`AddTransient`). Le directeur `Packs`, lui, est sans état : il ne fait qu'appeler des étapes sur le builder qu'on lui passe en paramètre. Une seule instance peut donc servir tout le monde sans risque (`AddSingleton`).

8. Non. Si `ConfigurationBuilder` lisait `ParametresVenteGlobaux.Instance.TauxTva`, la TVA serait figée à 20 % par une dépendance cachée et globale. Impossible de lui substituer un faux `IParametresVente` à 10 %, puisque le constructeur est privé, la classe scellée et l'instance unique pour tout le processus. Avec l'injection, la dépendance est visible dans le constructeur, et le test lui passe simplement `new TvaReduite()`. Dans une application ASP.NET Core, je choisirais donc la seconde version : une classe ordinaire `ParametresVente` enregistrée avec `AddSingleton<IParametresVente, ParametresVente>()`. Le conteneur garantit l'instance unique (et thread-safe), sans état global caché. Le code reste testable et respecte l'inversion des dépendances (le « D » de SOLID) et la responsabilité unique (la classe ne gère plus son unicité).


# TP 2 · Réponses

Binôme : Anthony et Nayir

## Partie A · Adapter

1. Diagramme de classes et participants :

```mermaid
classDiagram
  class IServicePaiement {
    <<interface>>
    +Payer(moyen, montantEuros) ResultatPaiement
  }
  class Caisse {
    +Encaisser(moyen, montantEuros) string
  }
  class AdaptateurPayFlux {
    -payFlux PayFluxClient
    +Payer(moyen, montantEuros) ResultatPaiement
  }
  class AdaptateurStripo {
    -stripo StripoGateway
    +Payer(moyen, montantEuros) ResultatPaiement
  }
  class PayFluxClient {
    +Debit(cardToken, amountCents, currency) int
  }
  class StripoGateway {
    +CreateCharge(request) ChargeResponse
  }
  Caisse --> IServicePaiement
  IServicePaiement <|.. AdaptateurPayFlux
  IServicePaiement <|.. AdaptateurStripo
  AdaptateurPayFlux --> PayFluxClient : délègue
  AdaptateurStripo --> StripoGateway : délègue
```

| Participant | Classe(s) |
|---|---|
| Target | `IServicePaiement` |
| Client | `Caisse` |
| Adaptee | `PayFluxClient`, `StripoGateway` |
| Adapter | `AdaptateurPayFlux`, `AdaptateurStripo` |

2. `PayFluxException` est un détail propre à PayFlux. Si elle remontait, la `Caisse` devrait la connaître et l'attraper : elle dépendrait du prestataire, alors qu'elle ne doit connaître que `IServicePaiement`. Changer de prestataire obligerait à modifier la `Caisse`, puisque Stripo signale ses erreurs autrement. L'adaptateur traduit donc l'erreur dans le vocabulaire d'AutoNova (`StatutPaiement.Indisponible`), comme il traduit les unités et les codes de réponse : toutes les conversions vers PayFlux sont regroupées au même endroit.

3. Un `double` est stocké en binaire et ne représente pas exactement la plupart des valeurs décimales : 0,1 ou 29 880,10 deviennent des approximations. Sur des montants financiers, cela produit des erreurs d'arrondi (un centime de trop ou de moins), qui s'accumulent dans les calculs et faussent les comparaisons. Le code d'AutoNova reste donc entièrement en `decimal`, et la conversion se fait uniquement dans l'adaptateur, au dernier moment, juste avant l'appel à Stripo. Aucun calcul n'est fait sur le `double`.

## Partie B · Decorator

4. Par héritage, il faut une classe par combinaison d'options et par modèle : 4 options donnent 2⁴ = 16 combinaisons (de « aucune » à « toutes »), soit 3 × 16 = **48 classes**. Encore faudrait-il doubler pour l'ordre de la garantie, qui change le prix. J'en ai écrit **5** : le décorateur abstrait `Option` et les 4 options (`Gps`, `ToitOuvrant`, `Attelage`, `ExtensionGarantie`). Les modèles sont des instances de la classe `Modele`, déjà fournie.

5. L'extension de garantie coûte 105 % de **ce qu'elle enveloppe**. Placée en dernier, elle enveloppe le modèle et le GPS, donc elle majore aussi le GPS : (24 900 + 450) × 1,05 = 26 617,50 €. Placée en premier, elle n'enveloppe que le modèle : 24 900 × 1,05 + 450 = 26 595 €. Le service commercial doit choisir un ordre (logiquement la garantie en dernier, puisqu'elle couvre tout le véhicule, options comprises). Pour l'imposer, on centralise la construction dans le `Configurateur` : il trie les codes selon un ordre fixe avant de les appliquer, au lieu de suivre l'ordre dans lequel le client les a cochés.

6. Deux fichiers : `Options.cs`, où j'ajoute une classe `Jantes19 : Option` (`+ jantes 19 pouces`, `+ 1 200 €`), et `Configurateur.cs`, où j'ajoute une ligne dans le dictionnaire (`["JANT19"] = v => new Jantes19(v)`). Aucune autre classe n'est modifiée : ni `Modele`, ni les autres options, ni le code client (principe ouvert/fermé).

## Partie C · Composite

7. La récursivité est dans le `Lot` : `PrixHt` et `NombreVehicules` font la somme de la même propriété sur chaque enfant, `Lignes` appelle `Lignes(niveau + 1)` sur chaque enfant, et `Contient` interroge chaque enfant. Quand un enfant est lui-même un lot, il refait la même chose avec ses propres enfants, jusqu'aux feuilles (`VehiculeVendu`), qui arrêtent la récursion. Sans la règle C.4, un lot pourrait se contenir lui-même, directement ou via un sous-lot. L'arbre deviendrait un graphe avec un cycle, et le premier calcul de prix tournerait sans fin jusqu'à une `StackOverflowException`, qui fait planter tout le processus.

8. C'est le choix de la **sûreté** : comme `Ajouter` n'existe que dans `Lot`, il est impossible d'ajouter un enfant à un `VehiculeVendu` ; l'erreur est détectée dès la compilation au lieu de lever une exception à l'exécution. Le prix pour le code client est la perte de **transparence** : pour construire un arbre, il doit manipuler un `Lot` et non un simple `IElementVendable`, et donc savoir s'il tient un lot ou une feuille. En revanche, pour lire l'arbre (prix, nombre, lignes), il traite tous les éléments de la même façon.

9. Le **Composite utilise le Decorator** : la feuille `VehiculeVendu` enveloppe un `IVehicule`, qui peut être un modèle décoré d'options (`new Attelage(Modeles.Lynx())`). Son nom est la description construite par la pile de décorateurs, et son prix est celui calculé couche par couche. On voit les deux patterns ensemble dans le test de la flotte : « Lynx + attelage : 19550 € ».

## Bonus · Proxy

10. Le proxy ne lit jamais l'heure système : il reçoit un `TimeProvider` dans son constructeur. Le test lui passe une `HorlogeManuelle`, un faux `TimeProvider` dont l'heure ne bouge que lorsqu'on appelle `Avancer`. Le test avance l'horloge de 59 minutes, puis d'une minute, et vérifie instantanément le nombre d'appels au service réel. Si le proxy appelait `DateTime.Now`, l'heure ne serait pas contrôlable : il faudrait vraiment attendre une heure pendant le test, ce qui est inacceptable, ou modifier le proxy pour y injecter une horloge. C'est le même principe que l'injection de dépendances du TP 1 : une dépendance cachée (l'heure système) rend le code impossible à tester.

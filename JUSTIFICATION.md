# Document de justification - TP3 BDD

Ce document justifie les choix techniques du projet : la stratégie de couverture des
scénarios, l'architecture et la représentation des données, et les bonnes pratiques BDD
mises en oeuvre. Les trois jeux implémentés sont le Morpion, le Tennis et le Mastermind.

---

## a. Analyse et justification des scénarios

### i. Identification des cas de test

Pour chaque jeu, la couverture a été construite selon trois familles de cas : les cas
**nominaux** (le jeu fonctionne comme prévu), les cas **limites** (les frontières des
règles) et les cas d'**erreur** (les actions interdites).

**Morpion.**
- Nominaux : "X" commence, alternance des joueurs, victoire par ligne, colonne et
  diagonale (couvertes par un `Scenario Outline` sur les quatre types d'alignement).
- Limites : le match nul (grille pleine sans alignement), qui est le cas frontière le
  plus facile à oublier.
- Erreur : jouer une case déjà occupée, et jouer après la fin de la partie. Ces deux
  cas vérifient que le moteur protège ses invariants (une case = une marque, une partie
  terminée est figée).

**Tennis.** Le jeu étant hiérarchique (points, jeux, sets, match), la couverture suit
cette hiérarchie du plus fin au plus grossier :
- Nominaux : progression des points 15/30/40 (`Scenario Outline`), gain d'un jeu par
  quatre points, gain d'un set 6-0, gain du match en deux sets.
- Limites : l'égalité (Deuce) à 40-40, l'avantage, la perte de l'avantage qui ramène à
  Deuce, les sets remportés 7-5 et 7-6, et le match encore en cours à un set partout.
  Ce sont les zones où les règles cessent d'être linéaires : ce sont donc les cas les
  plus porteurs de bugs et les plus testés.
- Erreur : la règle "un point ne peut plus être marqué une fois le match terminé" est
  garantie par le code (exception) et validée indirectement par les scénarios de fin de
  match, qui s'arrêtent exactement au bon moment.

**Mastermind.**
- Nominaux : proposition exacte qui gagne la partie, feedback correct sur des
  propositions variées (`Scenario Outline`).
- Limites : la **gestion des doublons**, cas classique où un algorithme naïf sur-compte
  les pions. Les exemples incluent volontairement un code avec doublons (`R R G B`) et
  des propositions avec doublons (`R R R R`) ou une couleur absente du code.
- Erreur / fin : la défaite après épuisement des tentatives, et le décompte des
  tentatives restantes.

### ii. Priorisation des scénarios

L'ordre de développement a suivi le cycle BDD, du **scénario le plus structurant** vers
les raffinements :

1. D'abord le **cas nominal minimal** qui fait exister le jeu (par exemple, au Morpion,
   "X commence" puis "victoire par alignement" ; au Tennis, la progression des points).
   Ces scénarios sont **critiques** : ils fixent l'API du moteur (les méthodes publiques,
   les propriétés d'état) et la structure des steps.
2. Ensuite les **cas limites** qui affinent les règles (Deuce/avantage, sets 7-5/7-6,
   doublons du Mastermind). Ils sont critiques pour la justesse mais viennent après,
   car ils s'appuient sur l'API déjà stabilisée.
3. Enfin les **cas d'erreur** (case occupée, jeu après la fin), considérés comme
   **secondaires** au sens du flux principal, mais indispensables à la robustesse.

Cette priorisation permet à chaque étape de repartir d'une base compilable et verte,
conformément au cycle rouge/vert du BDD.

---

## b. Architecture et représentation des données

### i. Lisibilité des données de test

Le choix de la représentation des données dans les fichiers `.feature` a été fait jeu
par jeu, pour maximiser la lisibilité métier :

- **Data Tables** pour les séquences d'actions. Au Morpion, une table `| player | cell |`
  décrit une partie coup par coup ; au Tennis, une table `| player |` liste les vainqueurs
  de jeux successifs, ce qui rend un set 7-5 ou 7-6 lisible d'un coup d'oeil.
- **Scenario Outline + Examples** pour les variations d'une même règle. Les alignements
  gagnants du Morpion, la progression des points du Tennis et les différents feedbacks du
  Mastermind sont exprimés comme des tables d'exemples : une ligne = un cas de test, ce
  qui densifie la couverture sans dupliquer le texte du scénario.
- **Background** au Mastermind pour factoriser le code secret commun à tous les scénarios
  du fichier, évitant de le répéter et signalant clairement le contexte partagé.

Les identifiants restent dans le vocabulaire du jeu (cases 1 a 9, couleurs `R G B Y`,
joueurs `A`/`B`), ce qui rend les tables directement compréhensibles par un lecteur non
technique.

### ii. Extensibilité

L'architecture est pensée pour qu'**ajouter un jeu ne nécessite de modifier aucun jeu
existant** (principe ouvert/fermé) :

- Un contrat commun minimal, `IPartie` (`Statut`, `Vainqueur`) avec l'enum
  `StatutPartie`, capture ce que tous les jeux partagent, sans forcer une abstraction
  artificielle sur ce qui les distingue (une grille, un score de tennis, un code secret
  n'ont volontairement pas la meme interface d'action).
- Chaque jeu est isolé dans **son propre namespace** (`JeuxLibrary.Morpion`,
  `JeuxLibrary.Tennis`, `JeuxLibrary.Mastermind`) et son propre dossier.
- Côté tests, **un fichier `.feature` et une classe de steps par jeu**.

Ajouter les Fléchettes ou le Bowling reviendrait donc à créer une classe, une feature et
une classe de steps, sans toucher au code des trois jeux actuels ni à `IPartie`.

---

## c. Stratégie BDD et bonnes pratiques

### i. Langage ubiquitaire

Chaque feature parle le vocabulaire de son domaine, et le code de production reprend ces
mêmes termes. Le Tennis manipule `Deuce`, `Advantage`, jeux et sets ; le Mastermind parle
de pions `well-placed` / `misplaced` ; le Morpion de cases, d'alignement et de match nul.
Les steps sont rédigés à ce niveau métier (`"A" scores a point`, `I guess "R R G B"`,
`the game is a draw`) plutôt qu'en termes techniques, ce qui rend les scénarios lisibles
comme une spécification exécutable.

### ii. Réutilisabilité (steps communs vs spécifiques)

Le choix assumé est d'avoir des **steps spécifiques par jeu**, regroupés dans une classe
de steps dédiée, plutôt que des steps génériques partagés. Deux raisons :

1. Reqnroll résout les steps par correspondance de texte **au niveau global** de
   l'assembly de tests. Des phrases génériques (par exemple `the winner is "X"`)
   partagées entre jeux créeraient des ambiguïtés ou des collisions de bindings.
2. Un vocabulaire propre à chaque jeu sert le langage ubiquitaire : `the game is a draw`
   (Morpion) est plus parlant qu'un `the result is ...` générique.

La réutilisation se fait donc **à l'intérieur d'un jeu** via des méthodes privées d'aide
(par exemple `GagnerUnJeu` au Tennis, qui marque quatre points, réutilisé par les steps
"gagne N jeux" et "gagne N sets" ; ou `Pions` au Mastermind qui transforme une chaine en
tableau de couleurs). Les scénarios expriment donc des intentions de haut niveau et
délèguent la mécanique répétitive à ces helpers.

### iii. Maintenance

Plusieurs choix facilitent la maintenance et l'évolution :

- **Isolation par jeu** : un changement de règle du Tennis ne touche que `Tennis.cs`,
  `Tennis.feature` et `TennisStepDefinitions.cs`. Le rayon d'impact de toute évolution
  est borné à un jeu.
- **État encapsulé** : chaque classe de jeu expose des propriétés en lecture seule et
  des méthodes d'action qui protègent ses invariants (une partie terminée est figée, une
  case ne peut être rejouée). Les tests s'appuient sur ces propriétés, pas sur des
  détails internes.
- **Séparation spécification / implémentation** : les `.feature` documentent le
  comportement attendu et servent de tests de non-régression. Les fichiers
  `*.feature.cs` sont générés par Reqnroll à la compilation et ne sont pas écrits à la
  main.
- **Simplifications documentées** : les écarts volontaires avec les règles réelles
  (jeu décisif simplifié du Tennis) sont notés dans le README, pour qu'un futur
  contributeur sache ce qui est un choix et non un oubli.

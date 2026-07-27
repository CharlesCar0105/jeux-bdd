# Jeux - TP3 BDD (Reqnroll)

Librairie .NET qui encapsule les **règles de plusieurs jeux** (gestion d'une partie,
tours, scores, fin de partie), développée en **BDD** avec Reqnroll, sans API ni affichage.

Trois jeux sont implémentés :

- **Morpion (Tic-Tac-Toe)** : grille 3x3, alignement de 3 marques, match nul.
- **Tennis** : match au meilleur des 3 sets (2 sets gagnants), avec points/jeux/sets.
- **Mastermind** : recherche d'un code secret avec indices bien placés / mal placés.

Le détail de la démarche, des choix de scénarios et de l'architecture se trouve dans
[`JUSTIFICATION.md`](JUSTIFICATION.md).

## Règles retenues (et simplifications)

**Morpion.** "X" commence, les joueurs alternent. Victoire par alignement de 3 marques
(ligne, colonne ou diagonale). Grille pleine sans alignement : match nul. Jouer une case
occupée, hors grille, ou après la fin de partie lève une erreur.

**Tennis.** Décompte des points 0 / 15 / 30 / 40, égalité (Deuce) à 40-40, avantage,
puis gain du jeu à 2 points d'écart. Set gagné à 6 jeux avec 2 jeux d'écart, ou 7-5 / 7-6.
Match au meilleur des 3 sets. Simplification : à 6-6 un seul jeu décisif départage (7-6)
au lieu d'un vrai jeu décisif (tie-break) compté au point.

**Mastermind.** Code secret de 4 pions, couleurs répétables, 10 tentatives maximum.
Chaque proposition renvoie le nombre de pions bien placés (bonne couleur et bonne
position) et mal placés (bonne couleur, mauvaise position), avec gestion correcte des
doublons. Trouver le code : partie gagnée ; tentatives épuisées : partie perdue.

## Architecture

- `JeuxLibrary/` : code de production
  - `IPartie.cs` : contrat commun (`Statut`, `Vainqueur`) et enum `StatutPartie`
  - `Morpion/Morpion.cs`
  - `Tennis/Tennis.cs`
  - `Mastermind/Mastermind.cs`, `Mastermind/Feedback.cs`
- `JeuxTests/` : tests BDD Reqnroll (MSTest)
  - `Features/` : un fichier `.feature` par jeu
  - `StepDefinitions/` : une classe de steps par jeu

Chaque jeu vit dans son propre namespace et implémente `IPartie`. Ajouter un jeu consiste
à créer une nouvelle classe, une nouvelle feature et ses steps, sans toucher aux jeux
existants (principe ouvert/fermé).

## Lancer les tests

```bash
dotnet test
```

32 scénarios couvrent les cas nominaux, limites et d'erreur des trois jeux.

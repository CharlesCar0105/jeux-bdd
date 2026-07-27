namespace JeuxLibrary.Morpion;

/// <summary>
/// Partie de morpion (Tic-Tac-Toe) sur une grille 3x3. Les cases sont numérotées de 1 à 9.
/// Le joueur "X" commence, puis les joueurs alternent.
/// </summary>
public sealed class Morpion : IPartie
{
    private static readonly int[][] Alignements =
    {
        new[] { 1, 2, 3 }, new[] { 4, 5, 6 }, new[] { 7, 8, 9 }, // lignes
        new[] { 1, 4, 7 }, new[] { 2, 5, 8 }, new[] { 3, 6, 9 }, // colonnes
        new[] { 1, 5, 9 }, new[] { 3, 5, 7 }                     // diagonales
    };

    private readonly Dictionary<int, string> _grille = new();

    /// <summary>Joueur dont c'est le tour ("X" ou "O").</summary>
    public string JoueurCourant { get; private set; } = "X";

    public StatutPartie Statut { get; private set; } = StatutPartie.EnCours;

    public string? Vainqueur { get; private set; }

    /// <summary>Vrai si la partie est terminée sans vainqueur (grille pleine).</summary>
    public bool EstNul => Statut == StatutPartie.Terminee && Vainqueur is null;

    /// <summary>
    /// Joue une case (1 à 9) pour le joueur courant, puis passe la main.
    /// Lève une exception si la partie est terminée, la case invalide ou déjà occupée.
    /// </summary>
    public void Jouer(int caseJouee)
    {
        if (Statut == StatutPartie.Terminee)
        {
            throw new InvalidOperationException("La partie est terminée : plus aucun coup n'est possible.");
        }

        if (caseJouee is < 1 or > 9)
        {
            throw new ArgumentOutOfRangeException(nameof(caseJouee), "La case doit être comprise entre 1 et 9.");
        }

        if (_grille.ContainsKey(caseJouee))
        {
            throw new InvalidOperationException($"La case {caseJouee} est déjà occupée.");
        }

        _grille[caseJouee] = JoueurCourant;

        if (EstGagnantPour(JoueurCourant))
        {
            Vainqueur = JoueurCourant;
            Statut = StatutPartie.Terminee;
        }
        else if (_grille.Count == 9)
        {
            Statut = StatutPartie.Terminee;
        }
        else
        {
            JoueurCourant = JoueurCourant == "X" ? "O" : "X";
        }
    }

    private bool EstGagnantPour(string joueur)
    {
        return Alignements.Any(ligne => ligne.All(c => _grille.GetValueOrDefault(c) == joueur));
    }
}

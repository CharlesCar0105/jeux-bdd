namespace JeuxLibrary.Tennis;

/// <summary>
/// Match de tennis entre deux joueurs, au meilleur des 3 sets (2 sets gagnants).
///
/// Simplifications assumées (documentées dans JUSTIFICATION.md) :
/// - décompte des points classique : 0 / 15 / 30 / 40, égalité (Deuce) et avantage ;
/// - un set est gagné à 6 jeux avec 2 jeux d'écart ; à 6-6 un jeu décisif départage
///   (score 7-6) au lieu d'un véritable jeu décisif (tie-break) au point.
/// </summary>
public sealed class Tennis : IPartie
{
    private readonly string _joueurA;
    private readonly string _joueurB;

    private int _pointsA;
    private int _pointsB;

    public Tennis(string joueurA, string joueurB)
    {
        _joueurA = joueurA;
        _joueurB = joueurB;
    }

    /// <summary>Jeux gagnés par chaque joueur dans le set en cours.</summary>
    public int JeuxA { get; private set; }
    public int JeuxB { get; private set; }

    /// <summary>Sets gagnés par chaque joueur dans le match.</summary>
    public int SetsA { get; private set; }
    public int SetsB { get; private set; }

    public StatutPartie Statut { get; private set; } = StatutPartie.EnCours;

    public string? Vainqueur { get; private set; }

    /// <summary>Score du jeu en cours ("15-30", "Deuce", "Advantage A", ...).</summary>
    public string ScoreJeu
    {
        get
        {
            if (_pointsA >= 3 && _pointsB >= 3)
            {
                if (_pointsA == _pointsB) return "Deuce";
                return _pointsA > _pointsB ? $"Advantage {_joueurA}" : $"Advantage {_joueurB}";
            }

            return $"{Terme(_pointsA)}-{Terme(_pointsB)}";
        }
    }

    /// <summary>Marque un point pour le joueur indiqué et met à jour jeux/sets/match.</summary>
    public void MarquerPoint(string joueur)
    {
        if (Statut == StatutPartie.Terminee)
        {
            throw new InvalidOperationException("Le match est terminé.");
        }

        var joueurA = EstJoueurA(joueur);
        if (joueurA) _pointsA++; else _pointsB++;

        if (JeuGagne(_pointsA, _pointsB))
        {
            GagnerJeu(joueurA);
        }
    }

    private void GagnerJeu(bool parJoueurA)
    {
        if (parJoueurA) JeuxA++; else JeuxB++;
        _pointsA = 0;
        _pointsB = 0;

        if (SetGagne(JeuxA, JeuxB))
        {
            GagnerSet(parJoueurA);
        }
    }

    private void GagnerSet(bool parJoueurA)
    {
        if (parJoueurA) SetsA++; else SetsB++;
        JeuxA = 0;
        JeuxB = 0;

        if (SetsA == 2 || SetsB == 2)
        {
            Statut = StatutPartie.Terminee;
            Vainqueur = parJoueurA ? _joueurA : _joueurB;
        }
    }

    // Un jeu est gagné dès 4 points avec au moins 2 points d'écart.
    private static bool JeuGagne(int a, int b) => (a >= 4 || b >= 4) && Math.Abs(a - b) >= 2;

    // Un set est gagné à 6 jeux avec 2 d'écart, ou au 7e jeu (départage 7-5 / 7-6).
    private static bool SetGagne(int a, int b)
        => (a >= 6 && a - b >= 2) || (b >= 6 && b - a >= 2) || a == 7 || b == 7;

    private bool EstJoueurA(string joueur)
    {
        if (joueur == _joueurA) return true;
        if (joueur == _joueurB) return false;
        throw new ArgumentException($"Joueur inconnu : {joueur}", nameof(joueur));
    }

    private static string Terme(int points) => points switch
    {
        0 => "0",
        1 => "15",
        2 => "30",
        _ => "40"
    };
}

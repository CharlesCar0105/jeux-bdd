namespace JeuxLibrary.Mastermind;

/// <summary>
/// Partie de Mastermind : un code secret de couleurs (répétitions autorisées) que le
/// joueur doit retrouver en un nombre limité de tentatives. Chaque proposition renvoie
/// un <see cref="Feedback"/> indiquant les pions bien placés et mal placés.
/// </summary>
public sealed class Mastermind : IPartie
{
    private readonly string[] _code;

    public Mastermind(IEnumerable<string> code, int maxTentatives = 10)
    {
        _code = code.ToArray();

        if (_code.Length == 0)
        {
            throw new ArgumentException("Le code secret ne peut pas être vide.", nameof(code));
        }

        if (maxTentatives < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxTentatives), "Il faut au moins une tentative.");
        }

        MaxTentatives = maxTentatives;
    }

    /// <summary>Nombre de pions du code secret.</summary>
    public int LongueurCode => _code.Length;

    public int MaxTentatives { get; }

    /// <summary>Nombre de tentatives déjà utilisées.</summary>
    public int TentativesUtilisees { get; private set; }

    /// <summary>Nombre de tentatives encore disponibles.</summary>
    public int TentativesRestantes => MaxTentatives - TentativesUtilisees;

    public StatutPartie Statut { get; private set; } = StatutPartie.EnCours;

    public string? Vainqueur { get; private set; }

    /// <summary>Vrai si le code a été trouvé.</summary>
    public bool EstGagne { get; private set; }

    /// <summary>Vrai si toutes les tentatives ont été épuisées sans trouver le code.</summary>
    public bool EstPerdu => Statut == StatutPartie.Terminee && !EstGagne;

    /// <summary>
    /// Soumet une proposition et renvoie l'indice correspondant. Met à jour le nombre de
    /// tentatives et l'état de la partie (gagnée si le code est trouvé, perdue si les
    /// tentatives sont épuisées).
    /// </summary>
    public Feedback Proposer(IEnumerable<string> proposition)
    {
        if (Statut == StatutPartie.Terminee)
        {
            throw new InvalidOperationException("La partie est terminée.");
        }

        var essai = proposition.ToArray();
        if (essai.Length != _code.Length)
        {
            throw new ArgumentException(
                $"La proposition doit contenir {_code.Length} pions.", nameof(proposition));
        }

        var feedback = CalculerFeedback(essai);
        TentativesUtilisees++;

        if (feedback.BienPlaces == _code.Length)
        {
            EstGagne = true;
            Statut = StatutPartie.Terminee;
            Vainqueur = "Codebreaker";
        }
        else if (TentativesRestantes == 0)
        {
            Statut = StatutPartie.Terminee;
        }

        return feedback;
    }

    private Feedback CalculerFeedback(string[] essai)
    {
        var bienPlaces = 0;
        for (var i = 0; i < _code.Length; i++)
        {
            if (essai[i] == _code[i])
            {
                bienPlaces++;
            }
        }

        // Total des couleurs communes (indépendamment de la position), borné par les
        // occurrences de chaque couleur dans le code ET dans la proposition.
        var communs = _code.Concat(essai).Distinct().Sum(couleur =>
            Math.Min(_code.Count(c => c == couleur), essai.Count(c => c == couleur)));

        return new Feedback(bienPlaces, communs - bienPlaces);
    }
}

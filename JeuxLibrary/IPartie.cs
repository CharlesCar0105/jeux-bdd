namespace JeuxLibrary;

/// <summary>État d'avancement d'une partie.</summary>
public enum StatutPartie
{
    EnCours,
    Terminee
}

/// <summary>
/// Contrat minimal commun à tous les jeux de la librairie. Chaque jeu (Morpion, Tennis,
/// Mastermind, ...) implémente ce contrat, ce qui permet d'ajouter un nouveau jeu sans
/// modifier les jeux existants.
/// </summary>
public interface IPartie
{
    /// <summary>Indique si la partie est en cours ou terminée.</summary>
    StatutPartie Statut { get; }

    /// <summary>Le vainqueur de la partie, ou <c>null</c> si indéterminé (partie en cours ou nulle).</summary>
    string? Vainqueur { get; }
}

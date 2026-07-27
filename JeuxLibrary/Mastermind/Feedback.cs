namespace JeuxLibrary.Mastermind;

/// <summary>
/// Indice renvoyé après une proposition : le nombre de pions bien placés (bonne couleur
/// ET bonne position) et le nombre de pions mal placés (bonne couleur, mauvaise position).
/// </summary>
public sealed record Feedback(int BienPlaces, int MalPlaces);

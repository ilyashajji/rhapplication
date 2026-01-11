namespace SlnGestionRH.Models;

/// <summary>
/// Représente un choix de réponse pour une question de QCM.
/// </summary>
public class AnswerOption
{
    /// <summary>
    /// Code de la réponse (A, B, C, D).
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Texte affiché pour la réponse.
    /// </summary>
    public string Text { get; set; } = string.Empty;
}



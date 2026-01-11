namespace SlnGestionRH.Models;

/// <summary>
/// Réponse de l'utilisateur à une question donnée.
/// </summary>
public class QuestionAnswerSubmission
{
    public string QuestionId { get; set; } = string.Empty;

    public string Language { get; set; } = string.Empty;

    /// <summary>
    /// Code de la réponse sélectionnée (A, B, C, D).
    /// </summary>
    public string SelectedAnswer { get; set; } = string.Empty;
}



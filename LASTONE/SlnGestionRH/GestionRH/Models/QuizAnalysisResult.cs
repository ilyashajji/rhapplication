using System.Collections.Generic;

namespace SlnGestionRH.Models;

/// <summary>
/// Résultat de l'analyse IA pour un QCM.
/// </summary>
public class QuizAnalysisResult
{
    public int TotalCorrect { get; set; }

    public int TotalQuestions { get; set; }

    public double TotalPercentage { get; set; }

    public List<LanguageScore> ScoresByLanguage { get; set; } = new();

    /// <summary>
    /// Profil global (Junior / Intermédiaire / Avancé).
    /// </summary>
    public string Profile { get; set; } = string.Empty;

    /// <summary>
    /// Message personnalisé associé au profil.
    /// </summary>
    public string Message { get; set; } = string.Empty;
}



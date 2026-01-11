using System;
using System.Collections.Generic;

namespace SlnGestionRH.Models;

/// <summary>
/// Payload envoyé à l'API IA pour analyser un QCM.
/// </summary>
public class QuizSubmissionRequest
{
    public string UserId { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public List<QuestionAnswerSubmission> Answers { get; set; } = new();
}



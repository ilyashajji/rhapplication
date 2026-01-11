using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SlnGestionRH.Models;

namespace SlnGestionRH.Services;

/// <summary>
/// Service d'appel à l'API IA pour analyser les réponses du QCM.
/// </summary>
public class IAService : IIAService
{
    private readonly HttpClient _httpClient;
    private readonly IQuestionBankService _questionBankService;
    private readonly ILogger<IAService> _logger;

    public IAService(HttpClient httpClient, IQuestionBankService questionBankService, ILogger<IAService> logger)
    {
        _httpClient = httpClient;
        _questionBankService = questionBankService;
        _logger = logger;
    }

    public async Task<QuizAnalysisResult> AnalyzeAsync(
        QuizSubmissionRequest submission,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.PostAsJsonAsync("/analyze", submission, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("L'appel à /analyze a échoué avec le statut {StatusCode} pour {UserId}",
                    response.StatusCode, submission.UserId);
                throw new HttpRequestException($"IA API returned {response.StatusCode}");
            }

            var apiResult = await response.Content.ReadFromJsonAsync<QuizAnalysisResult>(cancellationToken: cancellationToken);
            if (apiResult == null)
            {
                _logger.LogError("Réponse IA nulle ou invalide pour {UserId}", submission.UserId);
                throw new InvalidOperationException("IA result was null");
            }

            return apiResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'appel HTTP vers l'API IA pour {UserId}. Fallback local utilisé.", submission.UserId);
        }

        // Fallback : simulation locale si l'appel HTTP échoue
        return SimulateLocally(submission);
    }

    private QuizAnalysisResult SimulateLocally(QuizSubmissionRequest submission)
    {
        var allQuestions = _questionBankService.GetAllQuestions();

        var matched = new List<(QuestionAnswerSubmission ans, Question q)>();
        if (submission?.Answers != null)
        {
            foreach (var ans in submission.Answers)
            {
                if (ans == null) continue;
                var q = allQuestions.FirstOrDefault(x => x?.Id == ans.QuestionId);
                if (q != null)
                {
                    matched.Add((ans, q));
                }
            }
        }

        int totalQuestions = submission?.Answers?.Count ?? 0;
        int totalCorrect = matched.Count(x => x.ans.SelectedAnswer == x.q.CorrectOptionCode);

        var byLang = matched
            .GroupBy(x => x.q.Language)
            .Select(g =>
            {
                var correct = g.Count(x => x.ans.SelectedAnswer == x.q.CorrectOptionCode);

                return new LanguageScore
                {
                    Language = g.Key ?? "Inconnu",
                    Correct = correct,
                    Total = g.Count()
                };
            })
            .ToList();

        double totalPct = totalQuestions == 0 ? 0 : (double)totalCorrect / totalQuestions * 100.0;

        string profile;
        if (totalPct < 40) profile = "Junior";
        else if (totalPct < 75) profile = "Intermédiaire";
        else profile = "Avancé";

        string message = profile switch
        {
            "Junior" => "Vos bases sont en cours d’acquisition. Continuez à pratiquer les fondamentaux.",
            "Intermédiaire" => "Bon niveau global. Renforcez les langages les moins maîtrisés pour progresser.",
            "Avancé" => "Excellent score ! Votre profil correspond à un niveau avancé.",
            _ => "Profil non déterminé."
        };

        return new QuizAnalysisResult
        {
            TotalCorrect = totalCorrect,
            TotalQuestions = totalQuestions,
            TotalPercentage = totalPct,
            ScoresByLanguage = byLang,
            Profile = profile,
            Message = message
        };
    }
}



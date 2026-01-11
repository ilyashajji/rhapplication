using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SlnGestionRH.Models;
using SlnGestionRH.Services;
using SlnGestionRH.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SlnGestionRH.Controllers;

public class QuizController : Controller
{
    private readonly IQuestionBankService _questionBankService;
    private readonly IIAService _iaService;
    private readonly ILogger<QuizController> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IEmployeService _employeService;
    private readonly IEvaluationService _evaluationService;

    public QuizController(
        IQuestionBankService questionBankService,
        IIAService iaService,
        ILogger<QuizController> logger,
        IHttpClientFactory httpClientFactory,
        IEmployeService employeService,
        IEvaluationService evaluationService)
    {
        _questionBankService = questionBankService;
        _iaService = iaService;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _employeService = employeService;
        _evaluationService = evaluationService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var questions = _questionBankService.GetRandomQuestions(40);
        var employes = await _employeService.GetAllAsync();

        var model = new QuizViewModel
        {
            Questions = (questions ?? Array.Empty<Question>()).Select(q => new QuestionViewModel
            {
                QuestionId = q?.Id ?? string.Empty,
                Language = q?.Language ?? "Inconnu",
                Text = q?.Text ?? string.Empty,
                Answers = q?.Options?
                    .Select(o => new AnswerViewModel
                    {
                        Code = o?.Code ?? string.Empty,
                        Text = o?.Text ?? string.Empty
                    })
                    .ToList() ?? new List<AnswerViewModel>()
            }).ToList(),
            Employes = (employes ?? new List<Employe>())
                .OrderBy(e => e?.Nom ?? string.Empty)
                .Select(e => new SelectListItem
                {
                    Value = e?.Id ?? string.Empty,
                    Text = e != null ? $"{e.Nom} {e.Prenom}" : "Inconnu"
                })
                .ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(QuizViewModel model, CancellationToken cancellationToken)
    {
        // Validation serveur : s'assurer que toutes les questions sont répondues
        if (model.Questions == null || model.Questions.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Aucune question n'a été soumise.");
        }
        else
        {
            for (int i = 0; i < model.Questions.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(model.Questions[i].SelectedAnswer))
                {
                    ModelState.AddModelError($"Questions[{i}].SelectedAnswer",
                        "Veuillez sélectionner une réponse pour cette question.");
                }
            }
        }

        if (!ModelState.IsValid)
        {
            // Recharger les réponses à partir de la banque pour réafficher correctement la vue
            var allQuestions = _questionBankService.GetAllQuestions();
            if (model.Questions != null)
            {
                foreach (var vm in model.Questions)
                {
                    if (vm == null) continue;
                    var q = allQuestions.FirstOrDefault(x => x?.Id == vm.QuestionId);
                    if (q != null)
                    {
                        vm.Language = q.Language;
                        vm.Text = q.Text;
                        vm.Answers = q.Options?
                            .Select(o => new AnswerViewModel
                            {
                                Code = o?.Code ?? string.Empty,
                                Text = o?.Text ?? string.Empty
                            })
                            .ToList() ?? new List<AnswerViewModel>();
                    }
                }
            }

            var employes = await _employeService.GetAllAsync();
            model.Employes = (employes ?? new List<Employe>())
                .OrderBy(e => e?.Nom ?? string.Empty)
                .Select(e => new SelectListItem
                {
                    Value = e?.Id ?? string.Empty,
                    Text = e != null ? $"{e.Nom} {e.Prenom}" : "Inconnu"
                })
                .ToList();

            return View("Index", model);
        }

        try
        {
            var submission = new QuizSubmissionRequest
            {
                UserId = string.IsNullOrWhiteSpace(model.UserId) ? "anonymous" : model.UserId.Trim(),
                Date = DateTime.UtcNow
            };

            foreach (var q in model.Questions)
            {
                submission.Answers.Add(new QuestionAnswerSubmission
                {
                    QuestionId = q.QuestionId,
                    Language = q.Language,
                    // On envoie le code (A/B/C/D)
                    SelectedAnswer = q.SelectedAnswer!
                });
            }

            var result = await _iaService.AnalyzeAsync(submission, cancellationToken);
            model.Result = result;

            if (!string.IsNullOrEmpty(model.SelectedEmployeId))
            {
                var evaluation = new Evaluation
                {
                    EmployeId = model.SelectedEmployeId,
                    Date = DateTime.Now,
                    Resultat = (int)result.TotalPercentage,
                    QuizTitle = "Quiz Général"
                };
                await _evaluationService.CreateAsync(evaluation);

                var emp = await _employeService.GetByIdAsync(model.SelectedEmployeId);
                if (emp != null)
                {
                    ViewBag.Message = $"Félicitations {emp.Prenom} {emp.Nom}, votre score de {result.TotalPercentage:F0}% a été enregistré.";
                }
            }

            // Envoi des données au webhook n8n (non bloquant pour l'utilisateur)
            try
            {
                var client = _httpClientFactory.CreateClient("N8nWebhook");

                var payload = new
                {
                    Submission = submission,
                    Result = result
                };

                var response = await client.PostAsJsonAsync(
                    "https://ilyasadmin.app.n8n.cloud/webhook/quiz-submit",
                    payload,
                    cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    model.WebhookResponse = responseContent;
                    
                    try
                    {
                        var cleanedContent = responseContent.Trim();
                        var options = new JsonSerializerOptions 
                        { 
                            PropertyNameCaseInsensitive = true,
                            AllowTrailingCommas = true
                        };
                        var webhookResult = JsonSerializer.Deserialize<WebhookResponse>(
                            cleanedContent,
                            options);
                        
                        if (webhookResult != null)
                        {
                            model.WebhookResult = webhookResult;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Erreur lors du parsing du webhook");
                    }
                }
            }
            catch (Exception webhookEx)
            {
                _logger.LogError(webhookEx, "Erreur lors de l'envoi au webhook");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'analyse IA");
            ModelState.AddModelError(string.Empty, "Une erreur est survenue lors de l'analyse des réponses.");
        }

        // Pour réafficher les options après le POST
        var allQuestionsForDisplay = _questionBankService.GetAllQuestions();
        foreach (var vm in model.Questions)
        {
            var q = allQuestionsForDisplay.FirstOrDefault(x => x.Id == vm.QuestionId);
            if (q != null)
            {
                vm.Language = q.Language;
                vm.Text = q.Text;
                vm.Answers = q.Options
                    .Select(o => new AnswerViewModel
                    {
                        Code = o.Code,
                        Text = o.Text
                    })
                    .ToList();
            }
        }

        return View("Index", model);
    }
}

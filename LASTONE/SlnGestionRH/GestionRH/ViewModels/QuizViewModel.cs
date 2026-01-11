using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SlnGestionRH.Models;

namespace SlnGestionRH.ViewModels;

public class QuizViewModel
{
    [Display(Name = "Identifiant utilisateur")]
    public string? UserId { get; set; }

    [Required(ErrorMessage = "Veuillez sélectionner un employé.")]
    [Display(Name = "Employé")]
    public string? SelectedEmployeId { get; set; }

    public IEnumerable<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Employes { get; set; } = new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>();

    public List<QuestionViewModel> Questions { get; set; } = new();

    public QuizAnalysisResult? Result { get; set; }

    /// <summary>
    /// Réponse du webhook n8n après soumission du quiz (raw JSON).
    /// </summary>
    public string? WebhookResponse { get; set; }

    /// <summary>
    /// Réponse du webhook n8n parsée.
    /// </summary>
    public WebhookResponse? WebhookResult { get; set; }
}



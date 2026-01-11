using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SlnGestionRH.ViewModels;

public class QuestionViewModel
{
    public string QuestionId { get; set; } = string.Empty;

    public string Language { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;

    public List<AnswerViewModel> Answers { get; set; } = new();

    [Required(ErrorMessage = "Veuillez sélectionner une réponse.")]
    public string? SelectedAnswer { get; set; }
}



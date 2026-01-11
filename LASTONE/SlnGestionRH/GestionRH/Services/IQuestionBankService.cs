using System.Collections.Generic;
using SlnGestionRH.Models;

namespace SlnGestionRH.Services;

public interface IQuestionBankService
{
    IReadOnlyList<Question> GetAllQuestions();

    IReadOnlyList<Question> GetRandomQuestions(int count);
}



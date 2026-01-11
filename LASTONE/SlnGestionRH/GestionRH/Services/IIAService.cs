using System.Threading;
using System.Threading.Tasks;
using SlnGestionRH.Models;

namespace SlnGestionRH.Services;

public interface IIAService
{
    Task<QuizAnalysisResult> AnalyzeAsync(QuizSubmissionRequest submission, CancellationToken cancellationToken = default);
}



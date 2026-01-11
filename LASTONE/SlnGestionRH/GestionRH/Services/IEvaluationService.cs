using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public interface IEvaluationService
    {
        Task<IEnumerable<Evaluation>> GetAllAsync();
        Task<Evaluation?> GetByIdAsync(string id);
        Task<Evaluation> CreateAsync(Evaluation evaluation);
        Task<Evaluation> UpdateAsync(Evaluation evaluation);
        Task DeleteAsync(string id);
        Task<bool> ExistsAsync(string id);
    }
}


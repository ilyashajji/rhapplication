using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public interface IFeedbackIAService
    {
        Task<IEnumerable<FeedbackIA>> GetAllAsync();
        Task<FeedbackIA?> GetByIdAsync(string id);
        Task<FeedbackIA> CreateAsync(FeedbackIA feedbackIA);
        Task<FeedbackIA> UpdateAsync(FeedbackIA feedbackIA);
        Task DeleteAsync(string id);
        Task<bool> ExistsAsync(string id);
    }
}


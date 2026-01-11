using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public interface IFormationService
    {
        Task<IEnumerable<Formation>> GetAllAsync();
        Task<Formation?> GetByIdAsync(string id);
        Task<Formation> CreateAsync(Formation formation);
        Task<Formation> UpdateAsync(Formation formation);
        Task DeleteAsync(string id);
        Task<bool> ExistsAsync(string id);
    }
}


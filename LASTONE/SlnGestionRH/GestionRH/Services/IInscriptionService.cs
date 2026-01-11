using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public interface IInscriptionService
    {
        Task<IEnumerable<Inscription>> GetAllAsync();
        Task<Inscription?> GetByIdAsync(string id);
        Task<Inscription> CreateAsync(Inscription inscription);
        Task<Inscription> UpdateAsync(Inscription inscription);
        Task DeleteAsync(string id);
        Task<bool> ExistsAsync(string id);
    }
}


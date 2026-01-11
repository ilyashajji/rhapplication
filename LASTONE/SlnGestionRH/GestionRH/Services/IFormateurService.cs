using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public interface IFormateurService
    {
        Task<IEnumerable<Formateur>> GetAllAsync();
        Task<Formateur?> GetByIdAsync(string id);
        Task<Formateur> CreateAsync(Formateur formateur);
        Task<Formateur> UpdateAsync(Formateur formateur);
        Task DeleteAsync(string id);
        Task<bool> ExistsAsync(string id);
    }
}


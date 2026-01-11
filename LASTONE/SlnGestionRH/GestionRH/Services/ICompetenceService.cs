using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public interface ICompetenceService
    {
        Task<IEnumerable<Competence>> GetAllAsync();
        Task<Competence?> GetByIdAsync(string id);
        Task<Competence> CreateAsync(Competence competence);
        Task<Competence> UpdateAsync(Competence competence);
        Task DeleteAsync(string id);
        Task<bool> ExistsAsync(string id);
    }
}


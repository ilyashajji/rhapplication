using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public interface IEmployeService
    {
        Task<IEnumerable<Employe>> GetAllAsync();
        Task<Employe?> GetByIdAsync(string id);
        Task<Employe> CreateAsync(Employe employe);
        Task<Employe> UpdateAsync(Employe employe);
        Task DeleteAsync(string id);
        Task<bool> ExistsAsync(string id);
    }
}


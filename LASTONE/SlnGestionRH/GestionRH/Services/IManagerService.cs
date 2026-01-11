using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public interface IManagerService
    {
        Task<IEnumerable<Manager>> GetAllAsync();
        Task<Manager?> GetByIdAsync(string id);
        Task<Manager> CreateAsync(Manager manager);
        Task<Manager> UpdateAsync(Manager manager);
        Task DeleteAsync(string id);
        Task<bool> ExistsAsync(string id);
    }
}


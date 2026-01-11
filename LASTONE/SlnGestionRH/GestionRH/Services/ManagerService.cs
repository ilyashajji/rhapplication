using MongoDB.Driver;
using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public class ManagerService : IManagerService
    {
        private readonly IMongoCollection<Manager> _managers;

        public ManagerService(IMongoDatabase database)
        {
            _managers = database.GetCollection<Manager>("Managers");
        }

        public async Task<IEnumerable<Manager>> GetAllAsync()
        {
            return await _managers.Find(_ => true).ToListAsync();
        }

        public async Task<Manager?> GetByIdAsync(string id)
        {
            return await _managers.Find(m => m.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Manager> CreateAsync(Manager manager)
        {
            await _managers.InsertOneAsync(manager);
            return manager;
        }

        public async Task<Manager> UpdateAsync(Manager manager)
        {
            await _managers.ReplaceOneAsync(m => m.Id == manager.Id, manager);
            return manager;
        }

        public async Task DeleteAsync(string id)
        {
            await _managers.DeleteOneAsync(m => m.Id == id);
        }

        public async Task<bool> ExistsAsync(string id)
        {
            return await _managers.Find(m => m.Id == id).AnyAsync();
        }
    }
}

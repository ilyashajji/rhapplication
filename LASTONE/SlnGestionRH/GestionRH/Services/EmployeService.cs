using MongoDB.Driver;
using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public class EmployeService : IEmployeService
    {
        private readonly IMongoCollection<Employe> _employes;

        public EmployeService(IMongoDatabase database)
        {
            _employes = database.GetCollection<Employe>("Employes");
        }

        public async Task<IEnumerable<Employe>> GetAllAsync()
        {
            return await _employes.Find(_ => true).ToListAsync();
        }

        public async Task<Employe?> GetByIdAsync(string id)
        {
            return await _employes.Find(e => e.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Employe> CreateAsync(Employe employe)
        {
            await _employes.InsertOneAsync(employe);
            return employe;
        }

        public async Task<Employe> UpdateAsync(Employe employe)
        {
            await _employes.ReplaceOneAsync(e => e.Id == employe.Id, employe);
            return employe;
        }

        public async Task DeleteAsync(string id)
        {
            await _employes.DeleteOneAsync(e => e.Id == id);
        }

        public async Task<bool> ExistsAsync(string id)
        {
            return await _employes.Find(e => e.Id == id).AnyAsync();
        }
    }
}

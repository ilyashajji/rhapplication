using MongoDB.Driver;
using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public class CompetenceService : ICompetenceService
    {
        private readonly IMongoCollection<Competence> _competences;

        public CompetenceService(IMongoDatabase database)
        {
            _competences = database.GetCollection<Competence>("Competences");
        }

        public async Task<IEnumerable<Competence>> GetAllAsync()
        {
            return await _competences.Find(_ => true).ToListAsync();
        }

        public async Task<Competence?> GetByIdAsync(string id)
        {
            return await _competences.Find(c => c.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Competence> CreateAsync(Competence competence)
        {
            await _competences.InsertOneAsync(competence);
            return competence;
        }

        public async Task<Competence> UpdateAsync(Competence competence)
        {
            await _competences.ReplaceOneAsync(c => c.Id == competence.Id, competence);
            return competence;
        }

        public async Task DeleteAsync(string id)
        {
            await _competences.DeleteOneAsync(c => c.Id == id);
        }

        public async Task<bool> ExistsAsync(string id)
        {
            return await _competences.Find(c => c.Id == id).AnyAsync();
        }
    }
}

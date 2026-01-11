using MongoDB.Driver;
using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public class FormateurService : IFormateurService
    {
        private readonly IMongoCollection<Formateur> _formateurs;

        public FormateurService(IMongoDatabase database)
        {
            _formateurs = database.GetCollection<Formateur>("Formateurs");
        }

        public async Task<IEnumerable<Formateur>> GetAllAsync()
        {
            return await _formateurs.Find(_ => true).ToListAsync();
        }

        public async Task<Formateur?> GetByIdAsync(string id)
        {
            return await _formateurs.Find(f => f.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Formateur> CreateAsync(Formateur formateur)
        {
            await _formateurs.InsertOneAsync(formateur);
            return formateur;
        }

        public async Task<Formateur> UpdateAsync(Formateur formateur)
        {
            await _formateurs.ReplaceOneAsync(f => f.Id == formateur.Id, formateur);
            return formateur;
        }

        public async Task DeleteAsync(string id)
        {
            await _formateurs.DeleteOneAsync(f => f.Id == id);
        }

        public async Task<bool> ExistsAsync(string id)
        {
            return await _formateurs.Find(f => f.Id == id).AnyAsync();
        }
    }
}

using MongoDB.Driver;
using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public class FormationService : IFormationService
    {
        private readonly IMongoCollection<Formation> _formations;
        private readonly IMongoCollection<Competence> _competences;
        private readonly IMongoCollection<Formateur> _formateurs;

        public FormationService(IMongoDatabase database)
        {
            _formations = database.GetCollection<Formation>("Formations");
            _competences = database.GetCollection<Competence>("Competences");
            _formateurs = database.GetCollection<Formateur>("Formateurs");
        }

        public async Task<IEnumerable<Formation>> GetAllAsync()
        {
            var formations = await _formations.Find(_ => true).ToListAsync();

            if (formations.Any())
            {
                var competenceIds = formations.Select(f => f.CompetenceId).Where(id => id != null).Distinct().ToList();
                var formateurIds = formations.Select(f => f.FormateurId).Where(id => id != null).Distinct().ToList();

                var competences = await _competences.Find(c => competenceIds.Contains(c.Id)).ToListAsync();
                var formateurs = await _formateurs.Find(f => formateurIds.Contains(f.Id)).ToListAsync();

                foreach (var form in formations)
                {
                    if (form == null) continue;
                    form.Competence = competences.FirstOrDefault(c => c?.Id == form.CompetenceId);
                    form.Formateur = formateurs.FirstOrDefault(f => f?.Id == form.FormateurId);
                }
            }

            return formations ?? new List<Formation>();
        }

        public async Task<Formation?> GetByIdAsync(string id)
        {
            var formation = await _formations.Find(f => f.Id == id).FirstOrDefaultAsync();

            if (formation != null)
            {
                if (!string.IsNullOrEmpty(formation.CompetenceId))
                    formation.Competence = await _competences.Find(c => c.Id == formation.CompetenceId).FirstOrDefaultAsync();

                if (!string.IsNullOrEmpty(formation.FormateurId))
                    formation.Formateur = await _formateurs.Find(f => f.Id == formation.FormateurId).FirstOrDefaultAsync();
            }

            return formation;
        }

        public async Task<Formation> CreateAsync(Formation formation)
        {
            await _formations.InsertOneAsync(formation);
            return formation;
        }

        public async Task<Formation> UpdateAsync(Formation formation)
        {
            await _formations.ReplaceOneAsync(f => f.Id == formation.Id, formation);
            return formation;
        }

        public async Task DeleteAsync(string id)
        {
            await _formations.DeleteOneAsync(f => f.Id == id);
        }

        public async Task<bool> ExistsAsync(string id)
        {
            return await _formations.Find(f => f.Id == id).AnyAsync();
        }
    }
}

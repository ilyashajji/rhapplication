using MongoDB.Driver;
using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public class InscriptionService : IInscriptionService
    {
        private readonly IMongoCollection<Inscription> _inscriptions;
        private readonly IMongoCollection<Employe> _employes;
        private readonly IMongoCollection<Formation> _formations;

        public InscriptionService(IMongoDatabase database)
        {
            _inscriptions = database.GetCollection<Inscription>("Inscriptions");
            _employes = database.GetCollection<Employe>("Employes");
            _formations = database.GetCollection<Formation>("Formations");
        }

        public async Task<IEnumerable<Inscription>> GetAllAsync()
        {
            var inscriptions = await _inscriptions.Find(_ => true).ToListAsync();

            if (inscriptions.Any())
            {
                var employeIds = inscriptions.Select(i => i.EmployeId).Where(id => id != null).Distinct().ToList();
                var formationIds = inscriptions.Select(i => i.FormationId).Where(id => id != null).Distinct().ToList();

                var employes = await _employes.Find(e => employeIds.Contains(e.Id)).ToListAsync();
                var formations = await _formations.Find(f => formationIds.Contains(f.Id)).ToListAsync();

                foreach (var ins in inscriptions)
                {
                    if (ins == null) continue;
                    ins.Employe = employes.FirstOrDefault(e => e?.Id == ins.EmployeId);
                    ins.Formation = formations.FirstOrDefault(f => f?.Id == ins.FormationId);
                }
            }

            return inscriptions ?? new List<Inscription>();
        }

        public async Task<Inscription?> GetByIdAsync(string id)
        {
            var inscription = await _inscriptions.Find(i => i.Id == id).FirstOrDefaultAsync();

            if (inscription != null)
            {
                if (!string.IsNullOrEmpty(inscription.EmployeId))
                    inscription.Employe = await _employes.Find(e => e.Id == inscription.EmployeId).FirstOrDefaultAsync();

                if (!string.IsNullOrEmpty(inscription.FormationId))
                    inscription.Formation = await _formations.Find(f => f.Id == inscription.FormationId).FirstOrDefaultAsync();
            }

            return inscription;
        }

        public async Task<Inscription> CreateAsync(Inscription inscription)
        {
            inscription.DateInscription = DateTime.Now;
            await _inscriptions.InsertOneAsync(inscription);
            return inscription;
        }

        public async Task<Inscription> UpdateAsync(Inscription inscription)
        {
            await _inscriptions.ReplaceOneAsync(i => i.Id == inscription.Id, inscription);
            return inscription;
        }

        public async Task DeleteAsync(string id)
        {
            await _inscriptions.DeleteOneAsync(i => i.Id == id);
        }

        public async Task<bool> ExistsAsync(string id)
        {
            return await _inscriptions.Find(i => i.Id == id).AnyAsync();
        }
    }
}

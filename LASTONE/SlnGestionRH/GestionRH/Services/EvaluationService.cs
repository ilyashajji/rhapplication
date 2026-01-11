using MongoDB.Driver;
using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public class EvaluationService : IEvaluationService
    {
        private readonly IMongoCollection<Evaluation> _evaluations;
        private readonly IMongoCollection<Employe> _employes;
        private readonly IMongoCollection<Manager> _managers;
        private readonly IMongoCollection<Competence> _competences;
        private readonly IMongoCollection<FeedbackIA> _feedbacks;

        public EvaluationService(IMongoDatabase database)
        {
            _evaluations = database.GetCollection<Evaluation>("Evaluations");
            _employes = database.GetCollection<Employe>("Employes");
            _managers = database.GetCollection<Manager>("Managers");
            _competences = database.GetCollection<Competence>("Competences");
            _feedbacks = database.GetCollection<FeedbackIA>("FeedbackIAs");
        }

        public async Task<IEnumerable<Evaluation>> GetAllAsync()
        {
            var evaluations = await _evaluations.Find(_ => true).ToListAsync();

            if (evaluations.Any())
            {
                var employeIds = evaluations.Select(e => e.EmployeId).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();
                var managerIds = evaluations.Select(e => e.ManagerId).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();
                var competenceIds = evaluations.Select(e => e.CompetenceId).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();
                var evalIds = evaluations.Select(e => e.Id).ToList();

                var employes = await _employes.Find(x => employeIds.Contains(x.Id)).ToListAsync();
                var managers = await _managers.Find(x => managerIds.Contains(x.Id)).ToListAsync();
                var competences = await _competences.Find(x => competenceIds.Contains(x.Id)).ToListAsync();
                var feedbacks = await _feedbacks.Find(x => evalIds.Contains(x.EvaluationId)).ToListAsync();

                foreach (var eval in evaluations)
                {
                    if (eval == null) continue;
                    eval.Employe = employes.FirstOrDefault(x => x?.Id == eval.EmployeId);
                    eval.Manager = managers.FirstOrDefault(x => x?.Id == eval.ManagerId);
                    eval.Competence = competences.FirstOrDefault(x => x?.Id == eval.CompetenceId);
                    eval.FeedbackIA = feedbacks.FirstOrDefault(x => x?.EvaluationId == eval.Id);
                }
            }

            return evaluations ?? new List<Evaluation>();
        }

        public async Task<Evaluation?> GetByIdAsync(string id)
        {
            var evaluation = await _evaluations.Find(ev => ev.Id == id).FirstOrDefaultAsync();

            if (evaluation != null)
            {
                if (!string.IsNullOrEmpty(evaluation.EmployeId))
                    evaluation.Employe = await _employes.Find(x => x.Id == evaluation.EmployeId).FirstOrDefaultAsync();

                if (!string.IsNullOrEmpty(evaluation.ManagerId))
                    evaluation.Manager = await _managers.Find(x => x.Id == evaluation.ManagerId).FirstOrDefaultAsync();

                if (!string.IsNullOrEmpty(evaluation.CompetenceId))
                    evaluation.Competence = await _competences.Find(x => x.Id == evaluation.CompetenceId).FirstOrDefaultAsync();

                evaluation.FeedbackIA = await _feedbacks.Find(x => x.EvaluationId == id).FirstOrDefaultAsync();
            }

            return evaluation;
        }

        public async Task<Evaluation> CreateAsync(Evaluation evaluation)
        {
            await _evaluations.InsertOneAsync(evaluation);
            return evaluation;
        }

        public async Task<Evaluation> UpdateAsync(Evaluation evaluation)
        {
            await _evaluations.ReplaceOneAsync(ev => ev.Id == evaluation.Id, evaluation);
            return evaluation;
        }

        public async Task DeleteAsync(string id)
        {
            await _evaluations.DeleteOneAsync(ev => ev.Id == id);
        }

        public async Task<bool> ExistsAsync(string id)
        {
            return await _evaluations.Find(ev => ev.Id == id).AnyAsync();
        }
    }
}

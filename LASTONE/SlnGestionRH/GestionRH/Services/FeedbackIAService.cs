using MongoDB.Driver;
using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public class FeedbackIAService : IFeedbackIAService
    {
        private readonly IMongoCollection<FeedbackIA> _feedbackIAs;

        public FeedbackIAService(IMongoDatabase database)
        {
            _feedbackIAs = database.GetCollection<FeedbackIA>("FeedbackIAs");
        }

        public async Task<IEnumerable<FeedbackIA>> GetAllAsync()
        {
            return await _feedbackIAs.Find(_ => true).ToListAsync();
        }

        public async Task<FeedbackIA?> GetByIdAsync(string id)
        {
            return await _feedbackIAs.Find(fi => fi.Id == id).FirstOrDefaultAsync();
        }

        public async Task<FeedbackIA> CreateAsync(FeedbackIA feedbackIA)
        {
            feedbackIA.DateGeneration = DateTime.Now;
            await _feedbackIAs.InsertOneAsync(feedbackIA);
            return feedbackIA;
        }

        public async Task<FeedbackIA> UpdateAsync(FeedbackIA feedbackIA)
        {
            await _feedbackIAs.ReplaceOneAsync(fi => fi.Id == feedbackIA.Id, feedbackIA);
            return feedbackIA;
        }

        public async Task DeleteAsync(string id)
        {
            await _feedbackIAs.DeleteOneAsync(fi => fi.Id == id);
        }

        public async Task<bool> ExistsAsync(string id)
        {
            return await _feedbackIAs.Find(fi => fi.Id == id).AnyAsync();
        }
    }
}

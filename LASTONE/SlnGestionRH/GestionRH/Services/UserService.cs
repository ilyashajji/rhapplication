using MongoDB.Driver;
using SlnGestionRH.Models;

namespace SlnGestionRH.Services
{
    public class UserService
    {
        private readonly IMongoCollection<ApplicationUser> _users;

        public UserService(IMongoDatabase database)
        {
            _users = database.GetCollection<ApplicationUser>("ApplicationUsers");
        }

        public async Task<ApplicationUser?> GetByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;
            
            var emailLower = email.Trim().ToLowerInvariant();
            
            // On utilise ToLower() dans la requête pour ignorer la casse
            return await _users.Find(u => u.Email.ToLower() == emailLower).FirstOrDefaultAsync();
        }
    }
}

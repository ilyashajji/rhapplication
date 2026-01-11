using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SlnGestionRH.Models
{
    public class ApplicationUser
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!; // Plain text per request

        public string Role { get; set; } = null!; // "Admin", "Manager", "Employe"

        public string Nom { get; set; } = null!;

        public string Prenom { get; set; } = null!;
    }
}

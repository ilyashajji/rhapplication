using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SlnGestionRH.Models
{
    /// <summary>
    /// Représente un formateur qui propose des formations.
    /// </summary>
    public class Formateur
    {
        /// <summary>
        /// Identifiant unique du formateur.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        /// <summary>
        /// Nom de famille du formateur.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = null!;

        /// <summary>
        /// Prénom du formateur.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Prenom { get; set; } = null!;

        /// <summary>
        /// Formations proposées par ce formateur (relation 0..*).
        /// Non stocké dans MongoDB - récupéré par requête séparée.
        /// </summary>
        [BsonIgnore]
        public ICollection<Formation> Formations { get; set; } = new List<Formation>();
    }
}
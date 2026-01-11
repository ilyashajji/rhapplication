using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SlnGestionRH.Models
{
    /// <summary>
    /// Représente un manager qui réalise des évaluations d'employés.
    /// </summary>
    public class Manager
    {
        /// <summary>
        /// Identifiant unique du manager.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        /// <summary>
        /// Nom de famille du manager.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = null!;

        /// <summary>
        /// Prénom du manager.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Prenom { get; set; } = null!;

        /// <summary>
        /// Évaluations réalisées par ce manager (relation 0..*).
        /// Non stocké dans MongoDB - récupéré par requête séparée.
        /// </summary>
        [BsonIgnore]
        public ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
    }
}
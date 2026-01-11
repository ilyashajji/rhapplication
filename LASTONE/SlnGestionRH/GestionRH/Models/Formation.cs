using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SlnGestionRH.Models
{
    /// <summary>
    /// Représente une formation liée à une compétence et proposée par un formateur.
    /// </summary>
    public class Formation
    {
        /// <summary>
        /// Identifiant unique de la formation.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        /// <summary>
        /// Titre de la formation.
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Titre { get; set; } = null!;

        /// <summary>
        /// Description de la formation.
        /// </summary>
        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = null!;

        /// <summary>
        /// Durée de la formation en heures.
        /// </summary>
        public int DureeHeures { get; set; }

        /// <summary>
        /// Identifiant de la compétence correspondant à cette formation.
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        public string? CompetenceId { get; set; }

        /// <summary>
        /// Compétence correspondante (relation 1..* depuis Compétence).
        /// Non stocké dans MongoDB - récupéré par requête séparée via CompetenceId.
        /// </summary>
        [BsonIgnore]
        public Competence? Competence { get; set; }

        /// <summary>
        /// Identifiant du formateur qui propose cette formation.
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        public string? FormateurId { get; set; }

        /// <summary>
        /// Formateur qui propose cette formation (relation 1..* depuis Formateur).
        /// Non stocké dans MongoDB - récupéré par requête séparée via FormateurId.
        /// </summary>
        [BsonIgnore]
        public Formateur? Formateur { get; set; }

        /// <summary>
        /// Inscriptions associées à cette formation (relation 0..*).
        /// Non stocké dans MongoDB - récupéré par requête séparée.
        /// </summary>
        [BsonIgnore]
        public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
    }
}
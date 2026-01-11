using System;
using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SlnGestionRH.Models
{
    /// <summary>
    /// Représente l'inscription d'un employé à une formation.
    /// </summary>
    public class Inscription
    {
        /// <summary>
        /// Identifiant unique de l'inscription.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        /// <summary>
        /// Date de l'inscription.
        /// </summary>
        public DateTime DateInscription { get; set; }

        /// <summary>
        /// Statut de l'inscription (EnCours / Terminee / Annulee).
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string Statut { get; set; } = null!;

        /// <summary>
        /// Identifiant de la formation à laquelle l'inscription appartient.
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        public string? FormationId { get; set; }

        /// <summary>
        /// Formation à laquelle l'employé est inscrit (relation 1..* depuis Formation).
        /// Non stocké dans MongoDB - récupéré par requête séparée via FormationId.
        /// </summary>
        [BsonIgnore]
        public Formation? Formation { get; set; }

        /// <summary>
        /// Identifiant de l'employé qui s'inscrit.
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        public string? EmployeId { get; set; }

        /// <summary>
        /// Employé inscrit à la formation (relation 1..* depuis Employe).
        /// Non stocké dans MongoDB - récupéré par requête séparée via EmployeId.
        /// </summary>
        [BsonIgnore]
        public Employe? Employe { get; set; }
    }
}
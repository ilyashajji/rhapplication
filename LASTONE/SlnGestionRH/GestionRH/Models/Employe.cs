using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SlnGestionRH.Models
{
    /// <summary>
    /// Représente un employé de l'entreprise.
    /// </summary>
    public class Employe
    {
        /// <summary>
        /// Identifiant unique de l'employé.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        /// <summary>
        /// Nom de famille de l'employé.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = null!;

        /// <summary>
        /// Prénom de l'employé.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Prenom { get; set; } = null!;

        /// <summary>
        /// Poste occupé par l'employé.
        /// </summary>
        [Required]
        [MaxLength(150)]
        public string Poste { get; set; } = null!;

        /// <summary>
        /// Inscriptions de l'employé à des formations (relation 0..*).
        /// Non stocké dans MongoDB - récupéré par requête séparée.
        /// </summary>
        [BsonIgnore]
        public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();

        /// <summary>
        /// Évaluations dont cet employé est la personne évaluée (relation 0..*).
        /// Non stocké dans MongoDB - récupéré par requête séparée.
        /// </summary>
        [BsonIgnore]
        public ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
    }
}
using System;
using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SlnGestionRH.Models
{
    /// <summary>
    /// Représente une évaluation d'un employé par un manager sur une compétence.
    /// </summary>
    public class Evaluation
    {
        /// <summary>
        /// Identifiant unique de l'évaluation.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        /// <summary>
        /// Date de l'évaluation.
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Résultat de l'évaluation (par exemple une note).
        /// </summary>
        public int Resultat { get; set; }

        /// <summary>
        /// Commentaire libre associé à l'évaluation.
        /// </summary>
        [MaxLength(1000)]
        public string? Commentaire { get; set; }

        /// <summary>
        /// Identifiant du manager qui réalise l'évaluation.
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        public string? ManagerId { get; set; }

        /// <summary>
        /// Manager qui réalise l'évaluation (relation 1..* depuis Manager).
        /// Non stocké dans MongoDB - récupéré par requête séparée via ManagerId.
        /// </summary>
        [BsonIgnore]
        public Manager? Manager { get; set; }

        /// <summary>
        /// Identifiant de la compétence concernée.
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        public string? CompetenceId { get; set; }

        /// <summary>
        /// Compétence concernée par l'évaluation (relation 1..* depuis Compétence).
        /// Non stocké dans MongoDB - récupéré par requête séparée via CompetenceId.
        /// </summary>
        [BsonIgnore]
        public Competence? Competence { get; set; }

        /// <summary>
        /// Identifiant de l'employé évalué.
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        public string? EmployeId { get; set; }

        /// <summary>
        /// Employé évalué (relation 1..* depuis Employe).
        /// Non stocké dans MongoDB - récupéré par requête séparée via EmployeId.
        /// </summary>
        [BsonIgnore]
        public Employe? Employe { get; set; }

        /// <summary>
        /// Feedback IA éventuellement généré pour cette évaluation (relation 0..1).
        /// Non stocké dans MongoDB - récupéré par requête séparée.
        /// </summary>
        [BsonIgnore]
        public FeedbackIA? FeedbackIA { get; set; }

        /// <summary>
        /// Titre du quiz effectué (si applicable).
        /// </summary>
        [MaxLength(200)]
        public string? QuizTitle { get; set; }
    }
}
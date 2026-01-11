using System;
using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SlnGestionRH.Models
{
    /// <summary>
    /// Représente un feedback généré par l'IA à partir d'une évaluation.
    /// </summary>
    public class FeedbackIA
    {
        /// <summary>
        /// Identifiant unique du feedback IA.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        /// <summary>
        /// Résumé du feedback IA.
        /// </summary>
        [Required]
        [MaxLength(1000)]
        public string Resume { get; set; } = null!;

        /// <summary>
        /// Suggestions produites par l'IA.
        /// </summary>
        [Required]
        [MaxLength(2000)]
        public string Suggestions { get; set; } = null!;

        /// <summary>
        /// Date de génération du feedback IA.
        /// </summary>
        public DateTime DateGeneration { get; set; }

        /// <summary>
        /// Identifiant de l'évaluation source.
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        public string? EvaluationId { get; set; }

        /// <summary>
        /// Évaluation dont est issu ce feedback IA (relation 1..1).
        /// Non stocké dans MongoDB - récupéré par requête séparée via EvaluationId.
        /// </summary>
        [BsonIgnore]
        public Evaluation? Evaluation { get; set; }
    }
}
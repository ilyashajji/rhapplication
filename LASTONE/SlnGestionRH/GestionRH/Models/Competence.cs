using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SlnGestionRH.Models
{
    /// <summary>
    /// Représente une compétence évaluée et améliorée par des formations.
    /// </summary>
    public class Competence
    {
        /// <summary>
        /// Identifiant unique de la compétence.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        /// <summary>
        /// Nom de la compétence.
        /// </summary>
        [Required]
        [MaxLength(150)]
        public string Nom { get; set; } = null!;

        /// <summary>
        /// Description de la compétence.
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = null!;

        /// <summary>
        /// Niveau requis minimal pour considérer la compétence acquise.
        /// </summary>
        public int NiveauRequis { get; set; }

        /// <summary>
        /// Formations qui améliorent cette compétence (relation 0..*).
        /// Non stocké dans MongoDB - récupéré par requête séparée.
        /// </summary>
        [BsonIgnore]
        public ICollection<Formation> Formations { get; set; } = new List<Formation>();

        /// <summary>
        /// Évaluations associées à cette compétence (relation 0..*).
        /// Non stocké dans MongoDB - récupéré par requête séparée.
        /// </summary>
        [BsonIgnore]
        public ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
    }
}
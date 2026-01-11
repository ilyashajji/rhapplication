using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SlnGestionRH.Models;

/// <summary>
/// Représente une question de QCM technique.
/// </summary>
public class Question
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    /// <summary>
    /// Langage concerné (C#, C++, Java, JavaScript).
    /// </summary>
    public string Language { get; set; } = string.Empty;

    /// <summary>
    /// Intitulé de la question.
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Liste des choix possibles.
    /// </summary>
    public List<AnswerOption> Options { get; set; } = new();

    /// <summary>
    /// Code de la bonne réponse (A, B, C, D).
    /// </summary>
    public string CorrectOptionCode { get; set; } = string.Empty;
}



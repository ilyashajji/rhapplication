using System;
using System.Collections.Generic;
using System.Linq;
using MongoDB.Bson;
using SlnGestionRH.Models;

namespace SlnGestionRH.Services;

/// <summary>
/// Banque de questions pour le QCM technique.
/// </summary>
public class QuestionBankService : IQuestionBankService
{
    private readonly List<Question> _questions;
    private readonly Random _rng = new();

    public QuestionBankService()
    {
        _questions = BuildQuestionBank();
    }

    public IReadOnlyList<Question> GetAllQuestions() => _questions;

    public IReadOnlyList<Question> GetRandomQuestions(int count)
    {
        if (count <= 0)
        {
            return Array.Empty<Question>();
        }

        return _questions
            .OrderBy(_ => _rng.Next())
            .Take(count)
            .Select(q => new Question
            {
                Id = q?.Id,
                Language = q?.Language ?? string.Empty,
                Text = q?.Text ?? string.Empty,
                CorrectOptionCode = q?.CorrectOptionCode ?? string.Empty,
                Options = q?.Options?
                    .OrderBy(_ => _rng.Next())
                    .ToList() ?? new List<AnswerOption>()
            })
            .ToList();
    }

    private static List<Question> BuildQuestionBank()
    {
        var list = new List<Question>();

        void AddQuestion(string language, string text, string correctCode, string a, string b, string c, string d)
        {
            list.Add(new Question
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Language = language,
                Text = text,
                CorrectOptionCode = correctCode,
                Options = new List<AnswerOption>
                {
                    new() { Code = "A", Text = a },
                    new() { Code = "B", Text = b },
                    new() { Code = "C", Text = c },
                    new() { Code = "D", Text = d }
                }
            });
        }

        // C# (10 questions)
        AddQuestion("C#", "Quel mot-clé est utilisé pour définir une classe en C# ?", "A",
            "class", "struct", "interface", "record");
        AddQuestion("C#", "Quel type permet d'accepter une valeur null pour un int ?", "B",
            "int", "int?", "NullableInt", "var");
        AddQuestion("C#", "Quel mot-clé est utilisé pour l'héritage d'une classe ?", "C",
            "with", "implements", ":", "extends");
        AddQuestion("C#", "Lequel de ces types est une struct valeur ?", "D",
            "string", "object", "Task", "DateTime");
        AddQuestion("C#", "Quel mot-clé permet d'implémenter une interface ?", "A",
            ":", "implements", "interface", "using");
        AddQuestion("C#", "Quel mot-clé rend une classe non héritable ?", "B",
            "abstract", "sealed", "static", "readonly");
        AddQuestion("C#", "Quel mot-clé est utilisé pour gérer les exceptions ?", "C",
            "final", "catch", "try", "handle");
        AddQuestion("C#", "Quel mot-clé permet la déclaration d'une méthode asynchrone ?", "D",
            "task", "await", "yield", "async");
        AddQuestion("C#", "Quelle collection garantit l'unicité des éléments ?", "A",
            "HashSet<T>", "List<T>", "Queue<T>", "Stack<T>");
        AddQuestion("C#", "Quel mot-clé permet de libérer une ressource de manière déterministe ?", "B",
            "dispose", "using", "free", "delete");

        // C++ (10 questions)
        AddQuestion("C++", "Quel opérateur est utilisé pour accéder au membre via un pointeur ?", "C",
            ".", "::", "->", "&");
        AddQuestion("C++", "Quel conteneur de la STL garantit l'accès aléatoire en temps constant ?", "A",
            "std::vector", "std::list", "std::map", "std::forward_list");
        AddQuestion("C++", "Quel mot-clé est utilisé pour la compilation conditionnelle ?", "D",
            "constexpr", "static", "mutable", "#if");
        AddQuestion("C++", "Quel mot-clé permet de déclarer une fonction virtuelle pure ?", "B",
            "virtual = 0", "virtual ... = 0;", "override", "abstract");
        AddQuestion("C++", "Quel constructeur est appelé sans paramètre ?", "A",
            "constructeur par défaut", "constructeur de copie", "constructeur de déplacement", "destructeur");
        AddQuestion("C++", "Quel mot-clé empêche la modification d'une variable ?", "B",
            "static", "const", "mutable", "volatile");
        AddQuestion("C++", "Que signifie RAII ?", "C",
            "Resource Allocation In Interface", "Random Access In Iteration", "Resource Acquisition Is Initialization", "Runtime Allocation Is Immediate");
        AddQuestion("C++", "Quel header est utilisé pour std::string ?", "D",
            "<stdio.h>", "<iostream>", "<vector>", "<string>");
        AddQuestion("C++", "Quel opérateur est surchargé pour l'injection dans un flux de sortie ?", "A",
            "operator<<", "operator>>", "operator()", "operator=");
        AddQuestion("C++", "Quel conteneur permet l'association clé/valeur ordonnée ?", "B",
            "std::vector", "std::map", "std::stack", "std::array");

        // Java (10 questions)
        AddQuestion("Java", "Quel mot-clé empêche l'héritage d'une classe ?", "C",
            "static", "sealed", "final", "const");
        AddQuestion("Java", "Quel est le type de base pour un entier 32 bits ?", "A",
            "int", "long", "short", "byte");
        AddQuestion("Java", "Quel mot-clé est utilisé pour gérer les exceptions ?", "D",
            "error", "handle", "catch", "try");
        AddQuestion("Java", "Quel mot-clé est utilisé pour définir une interface ?", "B",
            "class", "interface", "implements", "extends");
        AddQuestion("Java", "Quelle structure permet de stocker des éléments ordonnés et indexés ?", "A",
            "ArrayList", "HashSet", "HashMap", "TreeSet");
        AddQuestion("Java", "Quel package contient les classes de collections principales ?", "C",
            "java.io", "java.net", "java.util", "java.lang.reflect");
        AddQuestion("Java", "Quel mot-clé est utilisé pour l'héritage d'une classe ?", "D",
            "implements", "with", "using", "extends");
        AddQuestion("Java", "Quel type correspond à une valeur booléenne primitive ?", "B",
            "Boolean", "boolean", "Bool", "int");
        AddQuestion("Java", "Quel mot-clé définit une méthode qui ne peut pas être redéfinie ?", "C",
            "sealed", "static", "final", "override");
        AddQuestion("Java", "Quel mot-clé permet de définir un bloc exécuté indépendamment du thread principal ?", "A",
            "Thread", "async", "await", "task");

        // JavaScript (10 questions)
        AddQuestion("JavaScript", "Quel mot-clé crée une variable à portée de bloc ?", "D",
            "var", "function", "const var", "let");
        AddQuestion("JavaScript", "Quel type est retourné par typeof null ?", "B",
            "null", "object", "undefined", "number");
        AddQuestion("JavaScript", "Quelle méthode convertit une chaîne JSON en objet ?", "A",
            "JSON.parse", "JSON.stringify", "JSON.toObject", "JSON.convert");
        AddQuestion("JavaScript", "Quel symbole est utilisé pour la déstructuration d'objet ?", "C",
            "[]", "()", "{}", "<>");
        AddQuestion("JavaScript", "Quelle méthode ajoute un élément à la fin d'un tableau ?", "D",
            "shift()", "unshift()", "pop()", "push()");
        AddQuestion("JavaScript", "Quel mot-clé définit une fonction asynchrone ?", "A",
            "async", "await", "then", "promise");
        AddQuestion("JavaScript", "Quel opérateur compare les valeurs et les types ?", "B",
            "==", "===", "!=", ">=");
        AddQuestion("JavaScript", "Quel objet global représente la promesse déjà résolue ?", "C",
            "Promise.reject", "Promise.then", "Promise.resolve", "Promise.done");
        AddQuestion("JavaScript", "Quelle méthode permet d'itérer et de transformer un tableau ?", "D",
            "forEach", "filter", "reduce", "map");
        AddQuestion("JavaScript", "Quelle instruction arrête une boucle immédiatement ?", "A",
            "break", "continue", "stop", "return");

        return list;
    }
}



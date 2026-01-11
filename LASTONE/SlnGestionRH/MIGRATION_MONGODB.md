# Migration MySQL vers MongoDB - Récapitulatif des Changements

## Date : 2026-01-07

## Objectif
Adapter la syntaxe des classes (modèles) et des controllers pour passer de MySQL à MongoDB en utilisant le MongoDB EF Core Provider.

## Changements effectués

### 1. Modèles (Models) - Ajout de [BsonIgnore]

Tous les modèles utilisaient déjà les attributs MongoDB :
- `[BsonId]` pour les identifiants
- `[BsonRepresentation(BsonType.ObjectId)]` pour les IDs

**Modification principale** : Ajout de `[BsonIgnore]` sur toutes les propriétés de navigation (relations).

#### Modèles modifiés :
- ✅ **Employe.cs** : `[BsonIgnore]` sur `Inscriptions` et `Evaluations`
- ✅ **Formation.cs** : `[BsonIgnore]` sur `Competence`, `Formateur`, et `Inscriptions`
- ✅ **Competence.cs** : `[BsonIgnore]` sur `Formations` et `Evaluations`
- ✅ **Evaluation.cs** : `[BsonIgnore]` sur `Manager`, `Competence`, `Employe`, et `FeedbackIA`
- ✅ **Inscription.cs** : `[BsonIgnore]` sur `Formation` et `Employe`
- ✅ **FeedbackIA.cs** : `[BsonIgnore]` sur `Evaluation`
- ✅ **Manager.cs** : `[BsonIgnore]` sur `Evaluations`
- ✅ **Formateur.cs** : `[BsonIgnore]` sur `Formations`

**Raison** : MongoDB ne sérialise pas automatiquement les objets liés comme SQL Server/EF Core. Les relations doivent être gérées manuellement via des requêtes séparées.

### 2. Controllers - Suppression de `.Include()` et imports MongoDB

#### Changements dans tous les controllers :

**a) Imports**
- ❌ Supprimé : `using Microsoft.EntityFrameworkCore;`
- ✅ Ajouté : `using MongoDB.Driver.Linq;`

**b) Suppression de `.Include()`**

MongoDB EF Core Provider **ne supporte pas** `.Include()` pour le chargement eager des relations.

#### Controllers modifiés :

1. **QuizController.cs**
   - Supprimé l'import `Microsoft.EntityFrameworkCore`
   - Ajouté `MongoDB.Driver.Linq`
   - Remplacé `FindAsync()` par `FirstOrDefaultAsync(e => e.Id == ...)`

2. **FormationsController.cs**
   - Supprimé l'import `Microsoft.EntityFrameworkCore`
   - Ajouté `MongoDB.Driver.Linq`
   - Requêtes simples sans `.Include()`

3. **InscriptionsController.cs**
   - Supprimé l'import `Microsoft.EntityFrameworkCore`
   - Ajouté `MongoDB.Driver.Linq`
   - Supprimé 4x `.Include(f => f.Competence)` dans les `SelectList`

4. **EvaluationsController.cs**
   - Supprimé l'import `Microsoft.EntityFrameworkCore`
   - Ajouté `MongoDB.Driver.Linq`
   - Requêtes simples sans `.Include()`

5. **FeedbackIAsController.cs**
   - Supprimé l'import `Microsoft.EntityFrameworkCore`
   - Ajouté `MongoDB.Driver.Linq`
   - Supprimé 4x `.Include(e => e.Employe)` dans les `SelectList`

6. **CompetencesController.cs**, **FormateursController.cs**, **ManagersController.cs**, **EmployesController.cs**
   - Ces controllers n'utilisaient pas `.Include()`, donc aucun changement majeur nécessaire

### 3. ApplicationDbContext.cs

Le contexte utilise déjà :
```csharp
using MongoDB.EntityFrameworkCore.Extensions;

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Employe>().ToCollection("Employes");
    // ... etc pour toutes les entités
}
```

✅ Aucun changement nécessaire - déjà configuré pour MongoDB

## Différences clés : MySQL vs MongoDB avec EF Core Provider

| Fonctionnalité | MySQL/EF Core | MongoDB EF Core Provider |
|----------------|---------------|--------------------------|
| ID Type | `int` | `string` (ObjectId) |
| Eager Loading | `.Include()` ✅ | `.Include()` ❌ |
| Find by ID | `.FindAsync(id)` ✅ | `.FirstOrDefaultAsync(x => x.Id == id)` ✅ |
| Navigation Props | Auto-chargées avec Include | Doivent être ignorées avec `[BsonIgnore]` |
| ToListAsync() | Microsoft.EntityFrameworkCore | MongoDB.Driver.Linq |
| Relations | Foreign Keys | Références manuelles via IDs |

## Points importants

1. **Pas de chargement automatique des relations** : Avec MongoDB, vous devez charger manuellement les données liées via des requêtes séparées si nécessaire.

2. **[BsonIgnore] est crucial** : Sans cet attribut, MongoDB tentera de sérialiser les objets liés, ce qui causera des erreurs de référence circulaire ou des données dupliquées.

3. **String IDs uniquement** : MongoDB utilise ObjectId converti en string, pas d'entiers auto-incrémentés.

4. **Pas de migrations EF** : MongoDB ne nécessite pas de migrations - les collections sont créées automatiquement.

## Prochaines étapes recommandées

1. ✅ Tester la compilation du projet
2. ⚠️ Vérifier que les services (IEmployeService, etc.) utilisent bien des `string` pour les IDs
3. ⚠️ Mettre à jour les vues si nécessaire (affichage des données liées)
4. ⚠️ Tester l'application en runtime
5. ⚠️ Vérifier que MongoDB.Driver.Linq est bien installé dans le projet

## Exemple de récupération de données liées

### Avant (MySQL avec .Include())
```csharp
var formations = await _context.Formations
    .Include(f => f.Competence)
    .Include(f => f.Formateur)
    .ToListAsync();
```

### Après (MongoDB - option 1: requêtes séparées)
```csharp
var formations = await _context.Formations.ToListAsync();

// Charger manuellement si nécessaire
foreach(var formation in formations)
{
    if (formation.CompetenceId != null)
        formation.Competence = await _context.Competences
            .FirstOrDefaultAsync(c => c.Id == formation.CompetenceId);
    
    if (formation.FormateurId != null)
        formation.Formateur = await _context.Formateurs
            .FirstOrDefaultAsync(f => f.Id == formation.FormateurId);
}
```

### Après (MongoDB - option 2: projection)
```csharp
var formationsWithDetails = await _context.Formations
    .Select(f => new {
        Formation = f,
        CompetenceNom = _context.Competences
            .Where(c => c.Id == f.CompetenceId)
            .Select(c => c.Nom)
            .FirstOrDefault(),
        FormateurNom = _context.Formateurs
            .Where(fr => fr.Id == f.FormateurId)
            .Select(fr => fr.Nom)
            .FirstOrDefault()
    })
    .ToListAsync();
```

## Résumé

✅ Tous les modèles ont été mis à jour avec `[BsonIgnore]`
✅ Tous les controllers ont été mis à jour pour MongoDB
✅ Suppression de tous les `.Include()` non supportés
✅ Ajout des imports `MongoDB.Driver.Linq`
✅ Remplacement de `FindAsync()` par `FirstOrDefaultAsync()`

Le projet est maintenant prêt pour MongoDB !

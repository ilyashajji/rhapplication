using Microsoft.AspNetCore.Authentication.Cookies;
using MongoDB.Driver;
using SlnGestionRH.Models;
using SlnGestionRH.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. SERVICES DE BASE
builder.Services.AddControllersWithViews();
builder.Services.AddAuthorization(); // Ajout indispensable pour [Authorize]

// 2. CONFIGURATION MONGODB
var connectionString = builder.Configuration.GetConnectionString("MongoConnection") 
                       ?? "mongodb://localhost:27017/dbgestionrh";
var mongoUrl = MongoUrl.Create(connectionString);
var databaseName = mongoUrl.DatabaseName ?? "dbgestionrh";

builder.Services.AddSingleton<IMongoClient>(sp => new MongoClient(connectionString));
builder.Services.AddScoped<IMongoDatabase>(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(databaseName));

// 3. CONFIGURATION AUTHENTIFICATION PAR COOKIE (MANUELLE - SANS IDENTITY)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "GestionRH.Auth";
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

// 4. ENREGISTREMENT DES SERVICES
builder.Services.AddScoped<IEmployeService, EmployeService>();
builder.Services.AddScoped<IManagerService, ManagerService>();
builder.Services.AddScoped<ICompetenceService, CompetenceService>();
builder.Services.AddScoped<IFormateurService, FormateurService>();
builder.Services.AddScoped<IFormationService, FormationService>();
builder.Services.AddScoped<IInscriptionService, InscriptionService>();
builder.Services.AddScoped<IEvaluationService, EvaluationService>();
builder.Services.AddScoped<IFeedbackIAService, FeedbackIAService>();
builder.Services.AddScoped<IQuestionBankService, QuestionBankService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddHttpClient<IIAService, IAService>();

var app = builder.Build();

// 5. PIPELINE HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 6. ENDPOINT IA ANALYZE (EXISTANT)
app.MapPost("/analyze", (QuizSubmissionRequest submission, IQuestionBankService questionBankService) =>
{
    var allQuestions = questionBankService.GetAllQuestions();
    
    int totalCorrect = 0;
    if (submission?.Answers != null)
    {
        foreach (var ans in submission.Answers)
        {
            if (ans == null) continue;
            var q = allQuestions.FirstOrDefault(x => x?.Id == ans.QuestionId);
            if (q != null && ans.SelectedAnswer == q.CorrectOptionCode)
            {
                totalCorrect++;
            }
        }
    }

    int totalQuestions = submission?.Answers?.Count ?? 0;
    double totalPct = totalQuestions == 0 ? 0 : (double)totalCorrect / totalQuestions * 100.0;

    return Results.Ok(new
    {
        TotalCorrect = totalCorrect,
        Percentage = totalPct,
        Profile = totalPct > 75 ? "Avancé" : "Junior"
    });
});

// 6. INITIALISATION / SEED (MONGODB)
try
{
    using (var scope = app.Services.CreateScope())
    {
        var database = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();
        var users = database.GetCollection<ApplicationUser>("ApplicationUsers");
        
        // Si aucun utilisateur n'existe, on crée l'admin par défaut
        if (!users.Find(_ => true).Any())
        {
            Console.WriteLine("--> Seeding Default Admin User...");
            users.InsertOne(new ApplicationUser
            {
                Email = "admin@gestionrh.com",
                Password = "Admin123!",
                Nom = "Administrateur",
                Prenom = "Système",
                Role = "Admin"
            });
            Console.WriteLine("--> Default Admin User Created Successfully.");
        }
        else
        {
            Console.WriteLine("--> Database already has users. Skipping seed.");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"--> SEED ERROR: {ex.Message}");
}

app.Run();

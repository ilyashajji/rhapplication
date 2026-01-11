using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SlnGestionRH.Models;
using SlnGestionRH.Services;

namespace SlnGestionRH.Controllers
{
    [Authorize]
    public class CompetencesController : Controller
    {
        private readonly ICompetenceService _competenceService;

        public CompetencesController(ICompetenceService competenceService)
        {
            _competenceService = competenceService;
        }

        public async Task<IActionResult> Index()
        {
            var competences = await _competenceService.GetAllAsync();
            return View(competences);
        }

        public async Task<IActionResult> Details(string? id)
        {
            if (id == null) return NotFound();

            var competence = await _competenceService.GetByIdAsync(id);
            if (competence == null) return NotFound();

            return View(competence);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nom,Description,NiveauRequis")] Competence competence)
        {
            if (ModelState.IsValid)
            {
                await _competenceService.CreateAsync(competence);
                return RedirectToAction(nameof(Index));
            }
            return View(competence);
        }

        public async Task<IActionResult> Edit(string? id)
        {
            if (id == null) return NotFound();

            var competence = await _competenceService.GetByIdAsync(id);
            if (competence == null) return NotFound();

            return View(competence);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,Nom,Description,NiveauRequis")] Competence competence)
        {
            if (id != competence.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _competenceService.UpdateAsync(competence);
                }
                catch
                {
                    if (!await _competenceService.ExistsAsync(competence.Id ?? ""))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(competence);
        }

        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null) return NotFound();

            var competence = await _competenceService.GetByIdAsync(id);
            if (competence == null) return NotFound();

            return View(competence);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _competenceService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}


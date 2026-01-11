using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SlnGestionRH.Models;
using SlnGestionRH.Services;

namespace SlnGestionRH.Controllers
{
    [Authorize]
    public class FormationsController : Controller
    {
        private readonly IFormationService _formationService;
        private readonly ICompetenceService _competenceService;
        private readonly IFormateurService _formateurService;

        public FormationsController(
            IFormationService formationService,
            ICompetenceService competenceService,
            IFormateurService formateurService)
        {
            _formationService = formationService;
            _competenceService = competenceService;
            _formateurService = formateurService;
        }

        public async Task<IActionResult> Index()
        {
            var formations = await _formationService.GetAllAsync();
            return View(formations);
        }

      
        public async Task<IActionResult> Details(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var formation = await _formationService.GetByIdAsync(id);
            if (formation == null)
                return NotFound();

            return View(formation);
        }

       
        public async Task<IActionResult> Create()
        {
            await LoadDropDowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Formation formation)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropDowns(formation);
                return View(formation);
            }

            await _formationService.CreateAsync(formation);
            return RedirectToAction(nameof(Index));
        }

      
        public async Task<IActionResult> Edit(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var formation = await _formationService.GetByIdAsync(id);
            if (formation == null)
                return NotFound();

            await LoadDropDowns(formation);
            return View(formation);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Formation formation)
        {
            if (id != formation.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await LoadDropDowns(formation);
                return View(formation);
            }

            if (!await _formationService.ExistsAsync(id))
                return NotFound();

            await _formationService.UpdateAsync(formation);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var formation = await _formationService.GetByIdAsync(id);
            if (formation == null)
                return NotFound();

            return View(formation);
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _formationService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropDowns(Formation? formation = null)
        {
            var competences = await _competenceService.GetAllAsync();
            var formateurs = await _formateurService.GetAllAsync();

            ViewData["CompetenceId"] = new SelectList(
                competences,
                "Id",
                "Nom",
                formation?.CompetenceId
            );

            ViewData["FormateurId"] = new SelectList(
                formateurs,
                "Id",
                "Nom",
                formation?.FormateurId
            );
        }
    }
}

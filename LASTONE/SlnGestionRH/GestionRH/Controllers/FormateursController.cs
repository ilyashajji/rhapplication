using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SlnGestionRH.Models;
using SlnGestionRH.Services;

namespace SlnGestionRH.Controllers
{
    [Authorize]
    public class FormateursController : Controller
    {
        private readonly IFormateurService _formateurService;

        public FormateursController(IFormateurService formateurService)
        {
            _formateurService = formateurService;
        }

        public async Task<IActionResult> Index()
        {
            var formateurs = await _formateurService.GetAllAsync();
            return View(formateurs);
        }

        public async Task<IActionResult> Details(string? id)
        {
            if (id == null) return NotFound();

            var formateur = await _formateurService.GetByIdAsync(id);
            if (formateur == null) return NotFound();

            return View(formateur);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nom,Prenom")] Formateur formateur)
        {
            if (ModelState.IsValid)
            {
                await _formateurService.CreateAsync(formateur);
                return RedirectToAction(nameof(Index));
            }
            return View(formateur);
        }

        public async Task<IActionResult> Edit(string? id)
        {
            if (id == null) return NotFound();

            var formateur = await _formateurService.GetByIdAsync(id);
            if (formateur == null) return NotFound();

            return View(formateur);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,Nom,Prenom")] Formateur formateur)
        {
            if (id != formateur.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _formateurService.UpdateAsync(formateur);
                }
                catch
                {
                    if (!await _formateurService.ExistsAsync(formateur.Id ?? ""))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(formateur);
        }

        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null) return NotFound();

            var formateur = await _formateurService.GetByIdAsync(id);
            if (formateur == null) return NotFound();

            return View(formateur);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _formateurService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}


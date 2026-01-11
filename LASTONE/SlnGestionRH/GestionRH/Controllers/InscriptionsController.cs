using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SlnGestionRH.Models;
using SlnGestionRH.Services;

namespace SlnGestionRH.Controllers
{
    [Authorize]
    public class InscriptionsController : Controller
    {
        private readonly IInscriptionService _inscriptionService;
        private readonly IEmployeService _employeService;
        private readonly IFormationService _formationService;

        public InscriptionsController(IInscriptionService inscriptionService, IEmployeService employeService, IFormationService formationService)
        {
            _inscriptionService = inscriptionService;
            _employeService = employeService;
            _formationService = formationService;
        }

        public async Task<IActionResult> Index()
        {
            var inscriptions = await _inscriptionService.GetAllAsync();
            return View(inscriptions);
        }

        public async Task<IActionResult> Details(string? id)
        {
            if (id == null) return NotFound();

            var inscription = await _inscriptionService.GetByIdAsync(id);
            if (inscription == null) return NotFound();

            return View(inscription);
        }

        public async Task<IActionResult> Create()
        {
            ViewData["EmployeId"] = new SelectList(await _employeService.GetAllAsync(), "Id", "Nom");
            ViewData["FormationId"] = new SelectList(await _formationService.GetAllAsync(), "Id", "Titre");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Statut,FormationId,EmployeId")] Inscription inscription)
        {
            if (ModelState.IsValid)
            {
                await _inscriptionService.CreateAsync(inscription);
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmployeId"] = new SelectList(await _employeService.GetAllAsync(), "Id", "Nom", inscription.EmployeId);
            ViewData["FormationId"] = new SelectList(await _formationService.GetAllAsync(), "Id", "Titre", inscription.FormationId);
            return View(inscription);
        }

        public async Task<IActionResult> Edit(string? id)
        {
            if (id == null) return NotFound();

            var inscription = await _inscriptionService.GetByIdAsync(id);
            if (inscription == null) return NotFound();

            ViewData["EmployeId"] = new SelectList(await _employeService.GetAllAsync(), "Id", "Nom", inscription.EmployeId);
            ViewData["FormationId"] = new SelectList(await _formationService.GetAllAsync(), "Id", "Titre", inscription.FormationId);
            return View(inscription);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,DateInscription,Statut,FormationId,EmployeId")] Inscription inscription)
        {
            if (id != inscription.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _inscriptionService.UpdateAsync(inscription);
                }
                catch
                {
                    if (!await _inscriptionService.ExistsAsync(inscription.Id ?? ""))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmployeId"] = new SelectList(await _employeService.GetAllAsync(), "Id", "Nom", inscription.EmployeId);
            ViewData["FormationId"] = new SelectList(await _formationService.GetAllAsync(), "Id", "Titre", inscription.FormationId);
            return View(inscription);
        }

        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null) return NotFound();

            var inscription = await _inscriptionService.GetByIdAsync(id);
            if (inscription == null) return NotFound();

            return View(inscription);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _inscriptionService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

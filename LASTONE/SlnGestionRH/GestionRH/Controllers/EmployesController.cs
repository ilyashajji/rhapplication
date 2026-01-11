using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SlnGestionRH.Models;
using SlnGestionRH.Services;

namespace SlnGestionRH.Controllers
{
    [Authorize]
    public class EmployesController : Controller
    {
        private readonly IEmployeService _employeService;

        public EmployesController(IEmployeService employeService)
        {
            _employeService = employeService;
        }

        // Liste des employés avec option de recherche simple
        [HttpGet]
        public async Task<IActionResult> Index(string? search)
        {
            var employes = await _employeService.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLowerInvariant();
                employes = employes
                    .Where(e =>
                        (!string.IsNullOrWhiteSpace(e.Nom) && e.Nom.ToLower().Contains(search)) ||
                        (!string.IsNullOrWhiteSpace(e.Prenom) && e.Prenom.ToLower().Contains(search)) ||
                        (!string.IsNullOrWhiteSpace(e.Poste) && e.Poste.ToLower().Contains(search)))
                    .ToList();
            }

            return View(employes);
        }

        public async Task<IActionResult> Details(string? id)
        {
            if (id == null) return NotFound();

            var employe = await _employeService.GetByIdAsync(id);
            if (employe == null) return NotFound();

            return View(employe);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nom,Prenom,Poste")] Employe employe)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _employeService.CreateAsync(employe);
                    TempData["SuccessMessage"] = "L'employé a été créé avec succès.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    TempData["ErrorMessage"] = "Une erreur est survenue lors de la création de l'employé.";
                }
            }
            return View(employe);
        }

        public async Task<IActionResult> Edit(string? id)
        {
            if (id == null) return NotFound();

            var employe = await _employeService.GetByIdAsync(id);
            if (employe == null) return NotFound();

            return View(employe);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,Nom,Prenom,Poste")] Employe employe)
        {
            if (id != employe.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _employeService.UpdateAsync(employe);
                    TempData["SuccessMessage"] = "Les informations de l'employé ont été mises à jour.";
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    if (!await _employeService.ExistsAsync(employe.Id ?? ""))
                        return NotFound();

                    TempData["ErrorMessage"] = "Une erreur est survenue lors de la mise à jour de l'employé.";
                }
            }
            return View(employe);
        }

        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null) return NotFound();

            var employe = await _employeService.GetByIdAsync(id);
            if (employe == null) return NotFound();

            return View(employe);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                await _employeService.DeleteAsync(id);
                TempData["SuccessMessage"] = "L'employé a été supprimé avec succès.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Une erreur est survenue lors de la suppression de l'employé.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}


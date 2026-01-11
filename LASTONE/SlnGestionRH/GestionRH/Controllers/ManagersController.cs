using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SlnGestionRH.Models;
using SlnGestionRH.Services;

namespace SlnGestionRH.Controllers
{
    [Authorize]
    public class ManagersController : Controller
    {
        private readonly IManagerService _managerService;

        public ManagersController(IManagerService managerService)
        {
            _managerService = managerService;
        }

        public async Task<IActionResult> Index()
        {
            var managers = await _managerService.GetAllAsync();
            return View(managers);
        }

        public async Task<IActionResult> Details(string? id)
        {
            if (id == null) return NotFound();

            var manager = await _managerService.GetByIdAsync(id);
            if (manager == null) return NotFound();

            return View(manager);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nom,Prenom")] Manager manager)
        {
            if (ModelState.IsValid)
            {
                await _managerService.CreateAsync(manager);
                return RedirectToAction(nameof(Index));
            }
            return View(manager);
        }

        public async Task<IActionResult> Edit(string? id)
        {
            if (id == null) return NotFound();

            var manager = await _managerService.GetByIdAsync(id);
            if (manager == null) return NotFound();

            return View(manager);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,Nom,Prenom")] Manager manager)
        {
            if (id != manager.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _managerService.UpdateAsync(manager);
                }
                catch
                {
                    if (!await _managerService.ExistsAsync(manager.Id ?? ""))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(manager);
        }

        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null) return NotFound();

            var manager = await _managerService.GetByIdAsync(id);
            if (manager == null) return NotFound();

            return View(manager);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _managerService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}


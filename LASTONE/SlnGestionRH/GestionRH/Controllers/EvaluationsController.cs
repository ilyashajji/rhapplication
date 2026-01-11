using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SlnGestionRH.Models;
using SlnGestionRH.Services;

namespace SlnGestionRH.Controllers
{
    [Authorize]
    public class EvaluationsController : Controller
    {
        private readonly IEvaluationService _evaluationService;
        private readonly IEmployeService _employeService;
        private readonly IManagerService _managerService;
        private readonly ICompetenceService _competenceService;

        public EvaluationsController(
            IEvaluationService evaluationService, 
            IEmployeService employeService, 
            IManagerService managerService, 
            ICompetenceService competenceService)
        {
            _evaluationService = evaluationService;
            _employeService = employeService;
            _managerService = managerService;
            _competenceService = competenceService;
        }

        public async Task<IActionResult> Index()
        {
            var evaluations = await _evaluationService.GetAllAsync();
            return View(evaluations);
        }

        public async Task<IActionResult> Details(string? id)
        {
            if (id == null) return NotFound();

            var evaluation = await _evaluationService.GetByIdAsync(id);
            if (evaluation == null) return NotFound();

            return View(evaluation);
        }

        public async Task<IActionResult> Create()
        {
            ViewData["EmployeId"] = new SelectList(await _employeService.GetAllAsync(), "Id", "Nom");
            ViewData["ManagerId"] = new SelectList(await _managerService.GetAllAsync(), "Id", "Nom");
            ViewData["CompetenceId"] = new SelectList(await _competenceService.GetAllAsync(), "Id", "Nom");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Resultat,Commentaire,ManagerId,CompetenceId,EmployeId")] Evaluation evaluation)
        {
            if (evaluation.ManagerId == null)
            {
                ModelState.AddModelError("ManagerId", "Le manager est requis pour une évaluation manuelle.");
            }
            if (evaluation.CompetenceId == null)
            {
                ModelState.AddModelError("CompetenceId", "La compétence est requise pour une évaluation manuelle.");
            }

            if (ModelState.IsValid)
            {
                await _evaluationService.CreateAsync(evaluation);
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmployeId"] = new SelectList(await _employeService.GetAllAsync(), "Id", "Nom", evaluation.EmployeId);
            ViewData["ManagerId"] = new SelectList(await _managerService.GetAllAsync(), "Id", "Nom", evaluation.ManagerId);
            ViewData["CompetenceId"] = new SelectList(await _competenceService.GetAllAsync(), "Id", "Nom", evaluation.CompetenceId);
            return View(evaluation);
        }

        public async Task<IActionResult> Edit(string? id)
        {
            if (id == null) return NotFound();

            var evaluation = await _evaluationService.GetByIdAsync(id);
            if (evaluation == null) return NotFound();

            ViewData["EmployeId"] = new SelectList(await _employeService.GetAllAsync(), "Id", "Nom", evaluation.EmployeId);
            ViewData["ManagerId"] = new SelectList(await _managerService.GetAllAsync(), "Id", "Nom", evaluation.ManagerId);
            ViewData["CompetenceId"] = new SelectList(await _competenceService.GetAllAsync(), "Id", "Nom", evaluation.CompetenceId);
            return View(evaluation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,Date,Resultat,Commentaire,ManagerId,CompetenceId,EmployeId")] Evaluation evaluation)
        {
            if (id != evaluation.Id) return NotFound();

            if (evaluation.ManagerId == null)
            {
                ModelState.AddModelError("ManagerId", "Le manager est requis pour une évaluation manuelle.");
            }
            if (evaluation.CompetenceId == null)
            {
                ModelState.AddModelError("CompetenceId", "La compétence est requise pour une évaluation manuelle.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _evaluationService.UpdateAsync(evaluation);
                }
                catch
                {
                    if (!await _evaluationService.ExistsAsync(evaluation.Id ?? ""))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmployeId"] = new SelectList(await _employeService.GetAllAsync(), "Id", "Nom", evaluation.EmployeId);
            ViewData["ManagerId"] = new SelectList(await _managerService.GetAllAsync(), "Id", "Nom", evaluation.ManagerId);
            ViewData["CompetenceId"] = new SelectList(await _competenceService.GetAllAsync(), "Id", "Nom", evaluation.CompetenceId);
            return View(evaluation);
        }

        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null) return NotFound();

            var evaluation = await _evaluationService.GetByIdAsync(id);
            if (evaluation == null) return NotFound();

            return View(evaluation);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _evaluationService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

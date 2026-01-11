using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SlnGestionRH.Models;
using SlnGestionRH.Services;

namespace SlnGestionRH.Controllers
{
    [Authorize]
    public class FeedbackIAsController : Controller
    {
        private readonly IFeedbackIAService _feedbackIAService;
        private readonly IEvaluationService _evaluationService;

        public FeedbackIAsController(IFeedbackIAService feedbackIAService, IEvaluationService evaluationService)
        {
            _feedbackIAService = feedbackIAService;
            _evaluationService = evaluationService;
        }

        public async Task<IActionResult> Index()
        {
            var feedbackIAs = await _feedbackIAService.GetAllAsync();
            return View(feedbackIAs);
        }

        public async Task<IActionResult> Details(string? id)
        {
            if (id == null) return NotFound();

            var feedbackIA = await _feedbackIAService.GetByIdAsync(id);
            if (feedbackIA == null) return NotFound();

            return View(feedbackIA);
        }

        public async Task<IActionResult> Create()
        {
            ViewData["EvaluationId"] = new SelectList(await _evaluationService.GetAllAsync(), "Id", "Id");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Resume,Suggestions,EvaluationId")] FeedbackIA feedbackIA)
        {
            if (ModelState.IsValid)
            {
                await _feedbackIAService.CreateAsync(feedbackIA);
                return RedirectToAction(nameof(Index));
            }
            ViewData["EvaluationId"] = new SelectList(await _evaluationService.GetAllAsync(), "Id", "Id", feedbackIA.EvaluationId);
            return View(feedbackIA);
        }

        public async Task<IActionResult> Edit(string? id)
        {
            if (id == null) return NotFound();

            var feedbackIA = await _feedbackIAService.GetByIdAsync(id);
            if (feedbackIA == null) return NotFound();

            ViewData["EvaluationId"] = new SelectList(await _evaluationService.GetAllAsync(), "Id", "Id", feedbackIA.EvaluationId);
            return View(feedbackIA);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,Resume,Suggestions,DateGeneration,EvaluationId")] FeedbackIA feedbackIA)
        {
            if (id != feedbackIA.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _feedbackIAService.UpdateAsync(feedbackIA);
                }
                catch
                {
                    if (!await _feedbackIAService.ExistsAsync(feedbackIA.Id ?? ""))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["EvaluationId"] = new SelectList(await _evaluationService.GetAllAsync(), "Id", "Id", feedbackIA.EvaluationId);
            return View(feedbackIA);
        }

        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null) return NotFound();

            var feedbackIA = await _feedbackIAService.GetByIdAsync(id);
            if (feedbackIA == null) return NotFound();

            return View(feedbackIA);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _feedbackIAService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

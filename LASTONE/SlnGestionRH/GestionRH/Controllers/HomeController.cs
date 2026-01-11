using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SlnGestionRH.Diagnostics;
using SlnGestionRH.Models;

namespace SlnGestionRH.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // #region agent log
            AgentDebugLogger.Log(
                hypothesisId: "H3",
                location: "HomeController.cs:18",
                message: "Index action invoked",
                data: new { user = User?.Identity?.Name ?? "anonymous" });
            // #endregion
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // #region agent log
            AgentDebugLogger.Log(
                hypothesisId: "H3",
                location: "HomeController.cs:28",
                message: "Error action invoked",
                data: new { requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            // #endregion
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

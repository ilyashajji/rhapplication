using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SlnGestionRH.Services;
using SlnGestionRH.Models;

namespace SlnGestionRH.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserService _userService;

        public AccountController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError(string.Empty, "Email et mot de passe requis.");
                return View();
            }

            // Récupération de l'utilisateur depuis MongoDB
            var user = await _userService.GetByEmailAsync(email);

            if (user == null)
            {
                Console.WriteLine($"--> LOGIN FAILED: User {email} not found in database.");
                ModelState.AddModelError(string.Empty, "Email ou mot de passe incorrect.");
                return View();
            }

            // COMPARAISON SIMPLE (EN CLAIR) - SANS IDENTITY / BCRYPT
            if (user.Password != password)
            {
                Console.WriteLine($"--> LOGIN FAILED: Password mismatch for user {email}.");
                ModelState.AddModelError(string.Empty, "Email ou mot de passe incorrect.");
                return View();
            }

            Console.WriteLine($"--> LOGIN SUCCESS: User {email} authenticated.");

            // CRÉATION MANUELLE DES CLAIMS (PAS DE JWT / PAS D'IDENTITY)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id ?? string.Empty),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(ClaimTypes.Name, $"{(user.Prenom ?? string.Empty)} {(user.Nom ?? string.Empty)}".Trim()),
                new Claim(ClaimTypes.Role, user.Role ?? "User")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8),
                IssuedUtc = DateTimeOffset.UtcNow
            };

            // SIGN-IN MANUEL VIA COOKIE
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            return RedirectToLocal(returnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }
    }
}

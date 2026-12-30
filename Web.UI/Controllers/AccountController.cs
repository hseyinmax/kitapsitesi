using CORE.Concretes.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Web.UI.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> signInManager;
        private readonly UserManager<IdentityUser> userManager;

        public AccountController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            this.signInManager = signInManager;
            this.userManager = userManager;
        }

        public IActionResult Login(string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto dto, string? returnUrl)
        {
            if (ModelState.IsValid)
            {
                var result = await signInManager.PasswordSignInAsync(dto.Email, dto.Password, isPersistent: false, lockoutOnFailure: true);
                if (result.Succeeded)
                {
                    return GoBack(returnUrl);
                }

                ModelState.AddModelError("", result.IsLockedOut
                    ? "Çok fazla hatalı deneme yapıldı. Birkaç dakika sonra tekrar deneyin."
                    : "E-posta veya şifre hatalı.");
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(dto);
        }

        public IActionResult Register(string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto dto, string? returnUrl)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser { UserName = dto.Email, Email = dto.Email };
                var result = await userManager.CreateAsync(user, dto.Password);
                if (result.Succeeded)
                {
                    await signInManager.SignInAsync(user, isPersistent: false);
                    return GoBack(returnUrl);
                }

                ModelState.AddModelError("", result.Errors.Any(e => e.Code == "DuplicateUserName")
                    ? "Bu e-posta ile bir hesap zaten var."
                    : "Hesap oluşturulamadı. E-posta adresini kontrol edin.");
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        private IActionResult GoBack(string? returnUrl)
        {
            return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl!) : RedirectToAction("Index", "Home");
        }
    }
}


using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SlipzyD2.Models;
using SlipzyD2.ViewModels;

namespace SlipzyD2.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // REGISTER - GET
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Dashboard");

            return View();
        }

        // REGISTER - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var email = model.Email.Trim();

            var existingUser = await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                ModelState.AddModelError(
                    "Email",
                    "An account with this email already exists. Please log in."
                );

                return View(model);
            }

            var user = new ApplicationUser
            {
                FullName = model.FullName.Trim(),
                UserName = email,
                Email = email
            };

            var result = await _userManager.CreateAsync(
                user,
                model.Password
            );

            if (result.Succeeded)
            {
                // Assign User claim to the newly registered account
                var claimResult = await _userManager.AddClaimAsync(
                    user,
                    new Claim(ClaimTypes.Role, "User")
                );

                if (!claimResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);

                    foreach (var error in claimResult.Errors)
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            error.Description
                        );
                    }

                    return View(model);
                }

                await _signInManager.SignInAsync(
                    user,
                    isPersistent: false
                );

                return RedirectToAction("Index", "Dashboard");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description
                );
            }

            return View(model);
        }

        // LOGIN - GET
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Dashboard");

            return View();
        }

        //// LOGIN - POST
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Login(LoginViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //        return View(model);

        //    var email = model.Email.Trim();

        //    // Find account using email
        //    var user = await _userManager.FindByEmailAsync(email);

        //    if (user == null)
        //    {
        //        ModelState.AddModelError(
        //            string.Empty,
        //            "Invalid email or password."
        //        );

        //        return View(model);
        //    }

        //    // Check whether the User claim already exists
        //    var claims = await _userManager.GetClaimsAsync(user);

        //    var hasUserClaim = claims.Any(c =>
        //        c.Type == ClaimTypes.Role &&
        //        c.Value == "User"
        //    );

        //    // Add User claim to previously registered accounts
        //    if (!hasUserClaim)
        //    {
        //        var claimResult = await _userManager.AddClaimAsync(
        //            user,
        //            new Claim(ClaimTypes.Role, "User")
        //        );

        //        if (!claimResult.Succeeded)
        //        {
        //            ModelState.AddModelError(
        //                string.Empty,
        //                "Unable to verify your account permissions. Please try again."
        //            );

        //            return View(model);
        //        }
        //    }

        //    // Sign in after ensuring the User claim exists
        //    var result = await _signInManager.PasswordSignInAsync(
        //        user.UserName!,
        //        model.Password,
        //        model.RememberMe,
        //        lockoutOnFailure: false
        //    );

        //    if (result.Succeeded)
        //    {
        //        return RedirectToAction("Index", "Dashboard");
        //    }

        //    ModelState.AddModelError(
        //        string.Empty,
        //        "Invalid email or password."
        //    );

        //    return View(model);
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var email = model.Email.Trim();

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid email or password.");

                return View(model);
            }

            // Verify password BEFORE changing account claims
            var result = await _signInManager.CheckPasswordSignInAsync(
                user,
                model.Password,
                lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid email or password.");

                return View(model);
            }

            // Check User claim
            var claims = await _userManager.GetClaimsAsync(user);

            if (!claims.Any(c =>
                c.Type == ClaimTypes.Role &&
                c.Value == "User"))
            {
                var claimResult = await _userManager.AddClaimAsync(
                    user,
                    new Claim(ClaimTypes.Role, "User"));

                if (!claimResult.Succeeded)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Unable to verify account permissions.");

                    return View(model);
                }
            }

            // Create authentication cookie with updated claims
            await _signInManager.SignInAsync(
                user,
                model.RememberMe);

            return RedirectToAction("Index", "Dashboard");
        }
        // LOGOUT - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }
    }
}

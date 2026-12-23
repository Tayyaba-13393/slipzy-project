
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SlipzyD2.Models;
using SlipzyD2.ViewModels;

namespace SlipzyD2.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public ProfileController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            return View(new ProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var passwordRequested =
                !string.IsNullOrWhiteSpace(model.CurrentPassword) ||
                !string.IsNullOrWhiteSpace(model.NewPassword) ||
                !string.IsNullOrWhiteSpace(model.ConfirmNewPassword);

            if (passwordRequested &&
                (string.IsNullOrWhiteSpace(model.CurrentPassword) ||
                 string.IsNullOrWhiteSpace(model.NewPassword) ||
                 string.IsNullOrWhiteSpace(model.ConfirmNewPassword)))
            {
                ModelState.AddModelError(
                    "",
                    "Complete all three password fields to change your password.");
            }

            if (!ModelState.IsValid)
                return View(model);

            var email = model.Email.Trim();

            var existing =
                await _userManager.FindByEmailAsync(email);

            if (existing != null && existing.Id != user.Id)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "This email is already registered.");

                return View(model);
            }

            if (!string.Equals(
                user.Email,
                email,
                StringComparison.OrdinalIgnoreCase))
            {
                var emailResult =
                    await _userManager.SetEmailAsync(user, email);

                if (!emailResult.Succeeded)
                {
                    foreach (var error in emailResult.Errors)
                        ModelState.AddModelError("", error.Description);

                    return View(model);
                }

                var usernameResult =
                    await _userManager.SetUserNameAsync(user, email);

                if (!usernameResult.Succeeded)
                {
                    foreach (var error in usernameResult.Errors)
                        ModelState.AddModelError("", error.Description);

                    return View(model);
                }
            }

            user.FullName = model.FullName.Trim();
            user.PhoneNumber = model.PhoneNumber?.Trim();

            var updateResult =
                await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                foreach (var error in updateResult.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            if (passwordRequested)
            {
                var passwordResult =
                    await _userManager.ChangePasswordAsync(
                        user,
                        model.CurrentPassword!,
                        model.NewPassword!);

                if (!passwordResult.Succeeded)
                {
                    foreach (var error in passwordResult.Errors)
                        ModelState.AddModelError("", error.Description);

                    return View(model);
                }
            }

            await _signInManager.RefreshSignInAsync(user);

            TempData["Success"] =
                "Your profile has been updated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}

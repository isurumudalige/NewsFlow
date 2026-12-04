using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsFlow.Data;

namespace NewsFlow.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        private readonly ApplicationDbContext _context;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        public IActionResult DeleteAccount()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAccountConfirmed()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return NotFound();

            // Remove newsletter preferences
            var preferences = await _context.UserNewsletterPreferences
                .Where(x => x.UserId == user.Id)
                .ToListAsync();

            _context.UserNewsletterPreferences.RemoveRange(preferences);

            await _context.SaveChangesAsync();

            user.IsDeleted = true;
            user.DeletedAt = DateTime.UtcNow;

            user.Email = $"deleted_{user.Id}@deleted.local";
            user.UserName = $"deleted_{user.Id}";

            user.NormalizedEmail = user.Email.ToUpper();
            user.NormalizedUserName = user.UserName.ToUpper();

            user.FirstName = "Deleted";
            user.LastName = "User";

            user.PhoneNumber = null;
            user.PhoneNumberConfirmed = false;

            await _userManager.UpdateAsync(user);

            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsFlow.Data;
using NewsFlow.Models.ViewModels;

namespace NewsFlow.Controllers
{
    [Authorize]
    public class NewsletterController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly UserManager<ApplicationUser> _userManager;
        public NewsletterController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        public async Task<IActionResult> Preferences()
        {
            if (!await HasPremiumAccess())
            {
                TempData["Error"] =
                    "Personalized newsletters are available to Premium subscribers only.";

                return RedirectToAction("Index", "Subscription");
            }

            var user = await _userManager.GetUserAsync(User);

            var selectedCategoryIds =
                await _context.UserNewsletterPreferences
                    .Where(x => x.UserId == user.Id)
                    .Select(x => x.CategoryId)
                    .ToListAsync();

            var previewArticles = 
                await _context.Articles
                    .Include(a => a.Category)
                    .Where(a => selectedCategoryIds.Contains(a.CategoryId))
                    .OrderByDescending(a => a.DateStamp)
                    .Take(5)
                    .ToListAsync();

            var vm = new NewsletterPreferencesViewModel
            {
                Categories = await _context.Categories.ToListAsync(),
                SelectedCategoryIds = selectedCategoryIds,
                PreviewArticles = previewArticles
            };

            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> SavePreferences(List<int> categoryIds)
        {
            if (!await HasPremiumAccess())
            {
                return RedirectToAction("Index", "Subscription");
            }
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login", "Account");

            var existing = _context.UserNewsletterPreferences
                .Where(p => p.UserId == user.Id);

            _context.UserNewsletterPreferences.RemoveRange(existing);

            foreach (var categoryId in categoryIds)
            {
                _context.UserNewsletterPreferences.Add(
                    new Models.UserNewsletterPreference
                    {
                        UserId = user.Id,
                        CategoryId = categoryId
                    });
            }
            await _context.SaveChangesAsync();
            TempData["Success"] =
                "Preferences saved successfully";

            return RedirectToAction(nameof(Preferences));
        }
        private async Task<bool> HasPremiumAccess()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return false;

            var subscription = await _context.Subscriptions
                .Include(s => s.SubscriptionType)
                .FirstOrDefaultAsync(s =>
                    s.UserId == user.Id &&
                    s.PaymentComplete &&
                    s.Expires > DateTime.UtcNow);

            if (subscription == null)
                return false;

            return subscription.SubscriptionType.HasPremiumAccess;
        }
    }
}

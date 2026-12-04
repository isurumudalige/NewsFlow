using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsFlow.Data;

namespace NewsFlow.Controllers
{
    public class ArchiveController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ArchiveController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Redirect("/Identity/Account/Login");

            var hasAccess = await _context.Subscriptions.AnyAsync(s =>
                s.UserId == user.Id &&
                s.PaymentComplete &&
                s.Expires > DateTime.UtcNow);

            if (!hasAccess)
                return RedirectToAction("Index", "Subscription");

            var articles = await _context.Articles
                .Where(a => a.IsArchived && a.Status == "Published")
                .OrderByDescending(a => a.DateStamp)
                .ToListAsync();

            return View(articles);
        }
    }
}

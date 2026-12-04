using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NewsFlow.Data;
using NewsFlow.Models;

namespace NewsFlow.Controllers
{
    public class ContactUsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ContactUsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new ContactUsViewModel();
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
                model.Email = user.Email ?? string.Empty;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ContactUsViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);

            _context.ContactUs.Add(new ContactUs
            {
                Name = model.Name.Trim(),
                Email = model.Email.Trim(),
                Title = model.Title,
                Description = model.Description.Trim(),
                UserId = user?.Id
            });
            await _context.SaveChangesAsync();

            TempData["ContactSent"] = true;
            return RedirectToAction(nameof(Index));
        }
    }
}
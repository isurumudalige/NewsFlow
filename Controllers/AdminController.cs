
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsFlow.Data;
using NewsFlow.Models;
using NewsFlow.Models.ViewModels;
using System.Numerics;
using NewsFlow.Services;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace NewsFlow.Controllers
{


    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IContactUsTriageService _triageService;
        private readonly IEmailSender _emailSender;

        public AdminController(RoleManager<IdentityRole> roleManager,
                                UserManager<ApplicationUser> userManager,
                                ApplicationDbContext context,
                                IContactUsTriageService triageService,
                                IEmailSender emailSender)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _context = context;
            _triageService = triageService;
            _emailSender = emailSender;
        }





        public async Task<IActionResult> AssignRole(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            var roles = _roleManager.Roles.ToList();

            var currentRoles =
                await _userManager.GetRolesAsync(user);

            var model = new AssignRoleViewModel
            {
                UserId = user.Id,
                Email = user.Email!,
                Roles = roles,
                CurrentRoles = currentRoles.ToList()
            };

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> AssignRole(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                ModelState.AddModelError("", "User not found.");
                return RedirectToAction("AssignRole");
            }

            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                ModelState.AddModelError("", "Role does not exist.");
                return RedirectToAction("AssignRole");
            }

            await _userManager.AddToRoleAsync(user, roleName);

            return RedirectToAction("Users");
        }
        public async Task<IActionResult> RemoveRole(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            await _userManager.RemoveFromRoleAsync(user, roleName);

            return RedirectToAction("Users");
        }
        public IActionResult Dashboard()
        {
            return View();
        }
        public async Task<IActionResult> Categories()
        {
            var categories = await _context.Categories.ToListAsync();
            return View(categories);
        }
        public IActionResult CreateCategory()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateCategory(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
            {
                ModelState.AddModelError("", "Category name is required.");
                return View(category);
            }

            bool exists = await _context.Categories
                .AnyAsync(c => c.Name == category.Name);

            if (exists)
            {
                ModelState.AddModelError("", "Category already exists.");
                return View(category);
            }

            _context.Categories.Add(category);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Categories));
        }
        public async Task<IActionResult> EditCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return NotFound();

            return View(category);
        }
        [HttpPost]
        public async Task<IActionResult> EditCategory(Category category)
        {
            if (!ModelState.IsValid)
                return View(category);

            _context.Categories.Update(category);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Categories));
        }
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return NotFound();

            bool hasArticles = await _context.Articles
                .AnyAsync(a => a.CategoryId == id);

            if (hasArticles)
            {
                TempData["Error"] =
                    $"Cannot delete '{category.Name}' because it contains articles.";

                return RedirectToAction(nameof(Categories));
            }

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                $"Category '{category.Name}' was deleted successfully.";

            return RedirectToAction(nameof(Categories));
        }
        public async Task<IActionResult> Users(
            string? searchTerm,
            string? accountType)
        {
            var users = await _userManager.Users.ToListAsync();

            var model = new List<UserRoleViewModel>();

            foreach (var user in users)
            {
                var roles =
                    (await _userManager.GetRolesAsync(user)).ToList();
                var subscription = await _context.Subscriptions
                .Include(s => s.SubscriptionType)
                .FirstOrDefaultAsync(s =>
                    s.UserId == user.Id &&
                    s.PaymentComplete &&
                    s.Expires > DateTime.UtcNow);

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    if (!user.Email!.Contains(
                        searchTerm,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                }

                if (accountType == "Users" && roles.Any())
                    continue;

                if (accountType == "Employees" && !roles.Any())
                    continue;

                if (accountType == "Admin" &&
                    !roles.Contains("Admin"))
                    continue;

                if (accountType == "Editor" &&
                    !roles.Contains("Editor"))
                    continue;

                if (accountType == "Writer" &&
                    !roles.Contains("Writer"))
                    continue;

                model.Add(new UserRoleViewModel
                {
                    UserId = user.Id,
                    Email = user.Email,

                    FirstName = user.FirstName,
                    LastName = user.LastName,

                    CreatedAt = user.CreatedAt,

                    SubscriptionType =
                    subscription?.SubscriptionType?.TypeName ?? "None",

                    Roles = roles
                });
            }
            ViewBag.SelectedAccountType = accountType;
            ViewBag.SearchTerm = searchTerm;

            return View(model);
        }
        public async Task<IActionResult> SubscriptionTypes()
        {
            var types = await _context.SubscriptionTypes.ToListAsync();

            return View(types);
        }

        public IActionResult CreateSubscriptionType()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateSubscriptionType(SubscriptionType subscriptionType)
        {
            if (!ModelState.IsValid)
                return View(subscriptionType);
            _context.SubscriptionTypes.Add(subscriptionType);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(SubscriptionTypes));
        }

        public async Task<IActionResult> EditSubscriptionType(int id)
        {
            var type = await _context.SubscriptionTypes.FindAsync(id);
            if (type == null)
                return NotFound();
            return View(type);
        }
        [HttpPost]
        public async Task<IActionResult> EditSubscriptionType(SubscriptionType subscriptionType)
        {
            if (!ModelState.IsValid)
                return View(subscriptionType);

            _context.SubscriptionTypes.Update(subscriptionType);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(SubscriptionTypes));
        }
        public async Task<IActionResult> DeleteSubscriptionType(int id)
        {
            var type = await _context.SubscriptionTypes.FindAsync(id);
            if (type == null)
                return NotFound();
            _context.SubscriptionTypes.Remove(type);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(SubscriptionTypes));
        }
        public async Task<IActionResult> SubscriptionStatistics()
        {
            var model = new SubscriptionStatisticsVM
            {
                TotalUsers = await _userManager.Users.CountAsync(),

                TotalSubscriptions =
                await _context.Subscriptions.CountAsync(),

                NewsletterSubscribers =
                    await _context.UserNewsletterPreferences
                    .Select(x => x.UserId)
                    .Distinct()
                    .CountAsync(),

                PremiumSubscribers =
                    await _context.Subscriptions
                    .Include(s => s.SubscriptionType)
                    .CountAsync(s => s.SubscriptionType.TypeName == "Premium Monthly"),

                BasicSubscribers =
                    await _context.Subscriptions
                    .Include(s => s.SubscriptionType)
                    .CountAsync(s => s.SubscriptionType.TypeName == "Basic Monthly")

            };
            return View(model);
        }
        public async Task<IActionResult> ContactUsMessages()
        {
            var messages = await _context.ContactUs
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(messages);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TriageContactUs(int id)
        {
            var message = await _context.ContactUs.FindAsync(id);
            if (message == null)
                return NotFound();

            if (message.Status != "New")
                return RedirectToAction(nameof(ContactUsMessages));

            var result = await _triageService.TriageAsync(message);

            message.Category = result.Category;
            message.Priority = result.Priority;
            message.DraftReply = result.DraftReply;
            message.Status = "Triaged";

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ContactUsMessages));
        }
        
        public async Task<IActionResult> ContactUsDetails(int id)
        {
            var message = await _context.ContactUs.FindAsync(id);
            if (message == null)
                return NotFound();

            return View(message);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveContact(int id, string draftReply)
        {
            var message = await _context.ContactUs.FindAsync(id);
            if (message == null)
                return NotFound();

            if (message.Status != "Triaged")
                return RedirectToAction(nameof(ContactUsMessages));

            message.DraftReply = draftReply?.Trim();
            message.ApprovedByUserId = _userManager.GetUserId(User);
            message.Status = "Approved";

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ContactUsMessages));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectContact(int id)
        {
            var message = await _context.ContactUs.FindAsync(id);
            if (message == null)
                return NotFound();

            if (message.Status != "Triaged")
                return RedirectToAction(nameof(ContactUsMessages));

            message.Status = "Rejected";

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ContactUsMessages));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendContactUsReply(int id)
        {
            var message = await _context.ContactUs.FindAsync(id);
            if (message == null)
                return NotFound();

            if (message.Status != "Approved" || string.IsNullOrWhiteSpace(message.DraftReply))
                return RedirectToAction(nameof(ContactUsMessages));

            var safeText = System.Net.WebUtility.HtmlEncode(message.DraftReply)
                .Replace("\n", "<br>");

            try
            {
                await _emailSender.SendEmailAsync(
                    message.Email,
                    $"Re: {message.Title}",
                    $"<p>{safeText}</p>");
            }
            catch (Exception)
            {
                TempData["Error"] = "Could not send the email. Please try again.";
                return RedirectToAction(nameof(ContactUsDetails), new { id });
            }

            message.Status = "Sent";
            message.SentAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ContactUsMessages));
        }
    }
}


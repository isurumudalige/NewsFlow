using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Build.Framework;
using Microsoft.EntityFrameworkCore;
using NewsFlow.Data;
using NewsFlow.Interfaces;
using NewsFlow.Models;
using NewsFlow.Models.Hubs;
using NewsFlow.Models.ViewModels;
using NewsFlow.Services;
using Microsoft.AspNetCore.Identity;
using static System.Net.Mime.MediaTypeNames;

namespace NewsFlow.Controllers
{
    [Authorize(Roles = "Editor")]
    public class EditorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly LookupService _lookup;
        private readonly IFileService _fileService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHubContext<NewsHub> _hubContext;

        public EditorController(ApplicationDbContext context, LookupService lookup, IFileService fileService, UserManager<ApplicationUser> userManager, IHubContext<NewsHub> hubContext)
        {
            _context = context;
            _lookup = lookup;
            _fileService = fileService;
            _userManager = userManager;
            _hubContext = hubContext;
        }


        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var unreadCount = await _context.Notifications
            .CountAsync(n =>
                n.UserId == userId &&
                !n.IsRead &&
                !n.IsResolved);

            var writers = _lookup.GetWriterLookup();

            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsResolved)
                .Join(
                    _context.Articles,
                    n => n.ArticleId,
                    a => a.Id,
                    (n, a) => new NotificationItemVM
                    {
                        NotificationId = n.Id,
                        ArticleId = a.Id,
                        Headline = a.Headline,
                        WriterName = writers[a.WriterId].FullName,
                        IsRead = n.IsRead
                    })
                .ToListAsync();

            var vm = new EditorDashboardVM
            {
                UnreadCount = unreadCount,
                Notifications = notifications
            };

            return View(vm);
        }


        public IActionResult Pending()
        {
            var articles = _context.Articles
                .Where(a => a.Status == "PendingReview")
                .ToList();

            var users = _context.Users.ToDictionary(u => u.Id, u => u.UserName);


            var writers = _lookup.GetWriterLookup();
            var categories = _lookup.GetCategoryNames();

            var vm = articles.Select(a => new PendingArticleVM
            {
                Id = a.Id,
                Headline = a.Headline,
                WriterEmail = writers[a.WriterId].Email,
                WriterName = writers[a.WriterId].FullName,
                CategoryName = categories[a.CategoryId],
                DateStamp = a.DateStamp
            }).ToList();

            return View(vm);
        }



        public IActionResult Review(int id)
        {
            var article = _context.Articles
                .Include(a => a.Category)
                .FirstOrDefault(a => a.Id == id);

            if (article == null)
                return NotFound();

            ViewBag.Categories = _context.Categories.ToList();

            return View(article);
        }



        [HttpPost]
        public async Task<IActionResult> Approve(Article model, IFormFile Image)
        {
            var article = _context.Articles.FirstOrDefault(a => a.Id == model.Id);

            if (article == null)
                return NotFound();

            if (article.Status != "Published")
            {
                article.Status = "Published";
            }

            article.IsArchived = false; // remove archive flag
            article.DateStamp = DateTime.UtcNow;
            article.ApprovedAt = DateTime.UtcNow;
            article.IsEditorsChoice = model.IsEditorsChoice;
            article.IsPremium = model.IsPremium;

            article.Headline = model.Headline;
            article.ContentSummary = model.ContentSummary;
            article.Content = model.Content;
            article.CategoryId = model.CategoryId;


            // If  selected a new image, upload it
            if (Image != null && Image.Length > 0)
            {
                article.ImageUrl = await _fileService.UploadFileToContainer(Image);
            }

            await _context.SaveChangesAsync();
            var pendingNotifications = await _context.Notifications
            .Where(n => n.ArticleId == article.Id)
            .ToListAsync();

            foreach (var notification in pendingNotifications)
            {
                notification.IsResolved = true;
            }

            _context.Notifications.Add(
                new Notification
                {
                    UserId = article.WriterId,
                    ArticleId = article.Id,
                    Message = $"Your article '{article.Headline}' was approved.",
                    Type = "Approved",
                    IsRead = false,
                    IsResolved = false,
                    CreatedAt = DateTime.UtcNow
                });

            await _context.SaveChangesAsync();

            //added for signalR
            await _hubContext.Clients.All.SendAsync(
                "ArticlePublished",
                article.Id,
                article.Slug,
                article.Headline,
                article.ImageUrl);

            //throw new Exception("SIGNALR SENT");
            return RedirectToAction("Pending");
        }





        public IActionResult Approved()
        {
            var approvedArticles = _context.Articles
                .Where(a => a.Status == "Published")
                .ToList();

            var writers = _lookup.GetWriterLookup();
            var categories = _lookup.GetCategoryNames();

            ViewBag.Writers = writers;
            ViewBag.Categories = categories;

            return View(approvedArticles);
        }


        [HttpPost]
        public async Task<IActionResult> Reject(int id, string reason)
        {
            var article = await _context.Articles.FirstOrDefaultAsync(a => a.Id == id);

            if (article == null)
                return NotFound();

            article.Status = "Rejected";
            article.RejectedAt = DateTime.Now;   // update date stamp
            article.EditorId = User.Identity.Name;
            article.RejectedReason = reason;

            _context.SaveChanges();
            var pendingNotifications = _context.Notifications
            .Where(n => n.ArticleId == article.Id)
            .ToList();

            foreach (var notification in pendingNotifications)
            {
                notification.IsResolved = true;
            }
            _context.Notifications.Add(
            new Notification
            {
                UserId = article.WriterId,
                ArticleId = article.Id,
                Message = $"Your article '{article.Headline}' was rejected.",
                Type = "Rejected",
                IsRead = false,
                IsResolved = false,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return RedirectToAction("Rejected");
        }


        public IActionResult Rejected()
        {
            var rejectedArticles = _context.Articles
                .Where(a => a.Status == "Rejected")
                .ToList();


            var writers = _lookup.GetWriterLookup();
            var categories = _lookup.GetCategoryNames();

            ViewBag.Writers = writers;
            ViewBag.Categories = categories;

            return View(rejectedArticles);
        }


        public IActionResult Archived()
        {
            var archivedArticles = _context.Articles
                .Where(a => a.IsArchived == true)
                .ToList();
            var writers = _lookup.GetWriterLookup();
            var categories = _lookup.GetCategoryNames();
            ViewBag.Writers = writers;
            ViewBag.Categories = categories;
            return View(archivedArticles);

            return RedirectToAction("Archived");
        }


        public IActionResult Preview(int id)
        {
            var article = _context.Articles.FirstOrDefault(a => a.Id == id);
            if (article == null) return NotFound();
            return View(article);
        }



        public IActionResult EditorChoice()
        {
            var all = _context.Articles
                .Where(a => a.IsEditorsChoice)
                .OrderByDescending(a => a.DateStamp)
                .ToList();

            var topFive = all.Take(5).ToList();
            var older = all.Skip(5).ToList();

            var vm = new EditorChoiceViewModel
            {
                TopFive = topFive,
                Older = older
            };

            return View(vm);
        }
        public async Task<IActionResult> OpenNotification(int id)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == id);

            if (notification == null)
                return NotFound();

            notification.IsRead = true;

            await _context.SaveChangesAsync();

            return RedirectToAction(
                nameof(Review),
                new { id = notification.ArticleId });
        }



    }
}

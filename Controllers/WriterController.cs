using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NewsFlow.Data;
using NewsFlow.Interfaces;
using NewsFlow.Models;
using NewsFlow.Models.ViewModels;
using NewsFlow.Services;
using Microsoft.AspNetCore.SignalR;
using NewsFlow.Hubs;

namespace NewsFlow.Controllers
{
    [Authorize(Roles = "Writer")]
    public class WriterController : Controller
    {
        private readonly IFileService _fileService;
        private readonly IWriterService _writerService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<NotificationHub> _hubContext;


        public WriterController(IFileService fileService, IWriterService writerService,
            UserManager<ApplicationUser> userManager, ApplicationDbContext context, IHubContext<NotificationHub> hubContext)
        {
            _fileService = fileService;
            _writerService = writerService;
            _userManager = userManager;
            _context = context;
            _hubContext = hubContext;
        }


        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public IActionResult Create()
        {
            var categories = _writerService.GetCategories();
            ViewBag.Categories = new SelectList(categories,"Id", "Name");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateArticleVM model)
        {
            if (!ModelState.IsValid)
            {
                var categories = _writerService.GetCategories();
                ViewBag.Categories = new SelectList(categories, "Id", "Name");
                return View(model);
            }


            //Upload image using FileService
            string imageUrl = await _fileService.UploadFileToContainer(model);

            //assign the uploaded URL to the ViewModel
            model.ImageUrl = imageUrl;

            string writerId = _userManager.GetUserId(User);
            var articleId = await _writerService.CreateArticleAsync(model, writerId);

            //get categery name
            var category = await _context.Categories.FindAsync(model.CategoryId);


            // Build preview model
            var preview = new CreateArticleVM
            {
                Id = articleId,
                Headline = model.Headline,
                Content = model.Content,
                ContentSummary = model.ContentSummary,
                CategoryId = model.CategoryId,
                CategoryName = category?.Name,
                ImageUrl = imageUrl
            };

            return View("Preview", preview);
        }





        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            
            var article = await _context.Articles
                .FirstOrDefaultAsync(a => a.Id == id);

            if (article.Status == "Published")
            {
                TempData["Error"] = "Published articles cannot be edited by writers.";
                return RedirectToAction("MyArticles");
            }


            if (article == null)
                return NotFound();


            if (article.Status == "Published")
            {
                TempData["Error"] = "Published articles cannot be edited by writers.";
                return RedirectToAction("MyArticles");
            }

            var model = new CreateArticleVM
            {
                Id = article.Id,
                Headline = article.Headline,
                Content = article.Content,
                ContentSummary = article.ContentSummary,
                CategoryId = article.CategoryId,
                ImageUrl = article.ImageUrl
            };

            var categories = _writerService.GetCategories();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");

            return View("Edit", model);
        }



        [HttpPost]
        public async Task<IActionResult> Edit(CreateArticleVM model)
        {
            var article = await _context.Articles.FindAsync(model.Id);

            if (article == null)
                return NotFound();

            var category = await _context.Categories.FindAsync(model.CategoryId);

            // Build preview model 
            var preview = new CreateArticleVM
            {
                Id = article.Id,
                Headline = model.Headline,
                Content = model.Content,
                ContentSummary = model.ContentSummary,
                CategoryId = model.CategoryId,
                CategoryName = category?.Name,
                ImageUrl = article.ImageUrl
            };

            // If user selected a new image, upload it
            if (model.Image != null)
                preview.ImageUrl = await _fileService.UploadFileToContainer(model);

            return View("PreviewEdit", preview);
        }






        [HttpPost]
        public async Task<IActionResult> SubmitForReview(CreateArticleVM model)
        {
            string writerId = _userManager.GetUserId(User);

            bool updated = await _writerService.MarkAsPendingReviewAsync(model, writerId);

            if (updated)
            {
                var editors = await _userManager.GetUsersInRoleAsync("Editor");

                var article = await _context.Articles
                    .FirstOrDefaultAsync(a => a.Id == model.Id);

                if (article != null)
                {
                    foreach (var editor in editors)
                    {
                        _context.Notifications.Add(
                       new Notification
                       {
                           UserId = editor.Id,
                           ArticleId = article.Id,
                           Message = $"New article '{article.Headline}' is waiting for review.",
                           Type = "ReviewRequest",
                           IsRead = false,
                           IsResolved = false,
                           CreatedAt = DateTime.UtcNow
                       }
);
                    }

                    await _context.SaveChangesAsync();
                    await _hubContext.Clients.All
                    .SendAsync("NotificationReceived");
                }
            }

            if (!updated)
            {
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }




        public IActionResult MyArticles()
        {
            var writerId = _userManager.GetUserId(User);

            var articles = _context.Articles
                .Where(a => a.WriterId == writerId)
                .OrderByDescending(a => a.DateStamp)
                .ToList();

            return View(articles);
        }


        [HttpPost]
        public async Task<IActionResult> SubmitEditForReview(CreateArticleVM model)
        {
            var article = await _context.Articles.FindAsync(model.Id);

            if (article == null)
                return NotFound();

            // Update article with preview values
            article.Headline = model.Headline;
            article.Content = model.Content;
            article.ContentSummary = model.ContentSummary;
            article.CategoryId = model.CategoryId;
            article.ImageUrl = model.ImageUrl;

            // Send back to editor for approval
            article.Status = "PendingReview";

            await _context.SaveChangesAsync();

            return RedirectToAction("MyArticles");
        }


        public async Task<IActionResult> OpenNotification(int id)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == id);

            if (notification == null)
                return NotFound();

            notification.IsRead = true;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyArticles));
        }




    }
}

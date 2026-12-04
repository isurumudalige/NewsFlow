using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsFlow.Data;
using NewsFlow.Interfaces;
using NewsFlow.Models;
using System.Diagnostics;

namespace NewsFlow.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IArticleService _articleService;

        private readonly HttpClient _httpClient;
        public HomeController(ApplicationDbContext db, IArticleService articleService, HttpClient httpClient)
        {
            _db = db;
            _articleService = articleService;
            _httpClient = httpClient;
        }
        public async Task<IActionResult> Index()
        {


            var latestHeadlines = await _articleService.GetLatestNewsArticleAsync();
            var articles = await _articleService.GetEditorsChoiceAsync(5);



            var vm = new FrontPageViewModel
            {
                LatestHeadlines = latestHeadlines.ToList(),
                EditorsChoiceNews = articles.ToList(),

               



                //// TECHNOLOGY
                //TechnologyNews = _db.Articles
                //    .Where(a => a.Category.Name == "Technology")
                //    .OrderByDescending(a => a.DateStamp)
                //    .Take(6)
                //    .ToList(),


                MostPopularNews = _db.Articles
                    .OrderByDescending(a => a.Views + a.Likes)
                    .Take(4)
                    .ToList(),

                //// SPORTS
                //SportsNews = _db.Articles
                //    .Where(a => a.Category.Name == "Sports")
                //    .OrderByDescending(a => a.DateStamp)
                //    .Take(3)
                //    .ToList(),

                //// HEALTH
                //HealthNews = _db.Articles
                //    .Where(a => a.Category.Name == "Health")
                //    .OrderByDescending(a => a.DateStamp)
                //    .Take(3)
                //    .ToList()

            };

            return View(vm);
        }
                



        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }








    }
}

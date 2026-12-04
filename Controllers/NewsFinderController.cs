using Microsoft.AspNetCore.Mvc;
using NewsFlow.Interfaces;
using NewsFlow.Services.AI;

namespace NewsFlow.Controllers
{
    public class NewsFinderController : Controller
    {
        private readonly IAIQueryProcessor _queryProcessor;
        private readonly IExternalNewsService _externalNewsService;
        private readonly ISearchHistoryService _searchHistoryService;

        public NewsFinderController(
            IAIQueryProcessor queryProcessor,
            IExternalNewsService externalNewsService,
            ISearchHistoryService searchHistoryService)
        {
            _queryProcessor = queryProcessor;
            _externalNewsService = externalNewsService;
            _searchHistoryService = searchHistoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.TopSearches =
                await _searchHistoryService.GetTopSearchesAsync();

            return View();
        }



        [HttpPost]
        public async Task<IActionResult> Search(string query)
        {
            await _searchHistoryService.SaveSearchAsync(query);

            var result =
                await _externalNewsService.SearchAsync(query);

            ViewBag.Query = query;

            return View("Results", result);
        }



    }
}
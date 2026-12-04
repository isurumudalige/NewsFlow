using Microsoft.AspNetCore.Mvc;
using NewsFlow.Interfaces;
using NewsFlow.Services; 

public class EditorsChoiceViewComponent : ViewComponent
{
    private readonly IArticleService _articleService;

    public EditorsChoiceViewComponent(IArticleService articleService)
    {
        _articleService = articleService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var articles = await _articleService.GetEditorsChoiceAsync(5);
        return View(articles);
    }
}
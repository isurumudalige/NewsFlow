using Microsoft.AspNetCore.Mvc;


using NewsFlow.Interfaces;

public class SidebarViewComponent : ViewComponent
{
    private readonly ISpotPriceService _spotPriceService;

    public SidebarViewComponent(ISpotPriceService spotPriceService)
    {
        _spotPriceService = spotPriceService;
    }

    public async Task<IViewComponentResult> InvokeAsync(string zone = "SE3")
    {
        var queryZone = ViewContext.HttpContext.Request.Query["zone"].ToString();
        if (!string.IsNullOrWhiteSpace(queryZone))
        {
            zone = queryZone;
        }
        zone ??= "SE3";
        var spotPrice = await _spotPriceService.GetSpotPriceAsync(DateTime.UtcNow);

        var swedishTz = TimeZoneInfo.FindSystemTimeZoneById("Europe/Stockholm");
        var currentHour = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, swedishTz).Hour;
        var entries = zone switch
        {
            "SE1" => spotPrice?.SE1,
            "SE2" => spotPrice?.SE2,
            "SE3" => spotPrice?.SE3,
            "SE4" => spotPrice?.SE4,
            _ => null
        };

        var currentPrice = entries?.FirstOrDefault(e => e.hour == currentHour)?.price_sek;
        var currentPriceInSek = currentPrice.HasValue ? currentPrice.Value / 100 : (float?)null;

        ViewBag.SelectedZone = zone;
        ViewBag.CurrentSpotPrice = currentPriceInSek?.ToString("F2") ?? "N/A";

        return View(spotPrice);
    }
}
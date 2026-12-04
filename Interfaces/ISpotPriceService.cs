using NewsFlow.Models;

namespace NewsFlow.Interfaces
{
    public interface ISpotPriceService
    {
        Task<SpotPrice?> GetSpotPriceAsync(DateTime Date);
    }
}

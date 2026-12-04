using Microsoft.EntityFrameworkCore;
using NewsFlow.Data;
using NewsFlow.Interfaces;
using NewsFlow.Models;
using System.Text.RegularExpressions;

public class SearchHistoryService : ISearchHistoryService
{
    private readonly ApplicationDbContext _context;

    public SearchHistoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task SaveSearchAsync(string query)
    {
        query = Regex.Replace(query, @"[^\w\s]", "");
        query = query.Trim().ToLowerInvariant();

        var existing = await _context.SearchHistories
            .FirstOrDefaultAsync(x => x.Query == query);

        if (existing != null)
        {
            existing.SearchCount++;
            existing.LastSearchedAt = DateTime.UtcNow;
        }
        else
        {
            _context.SearchHistories.Add(new SearchHistory
            {
                Query = query,
                SearchCount = 1,
                LastSearchedAt = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();
    }

    public async Task<List<SearchHistory>> GetTopSearchesAsync(int count = 10)
    {
        return await _context.SearchHistories
            .OrderByDescending(x => x.SearchCount)
            .Take(count)
            .ToListAsync();
    }
}

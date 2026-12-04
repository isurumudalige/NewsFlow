using NewsFlow.Data;

namespace NewsFlow.Services
{
    public class LookupService
    {
        private readonly ApplicationDbContext _context;

        public LookupService(ApplicationDbContext context)
        {
            _context = context;
        }



        public Dictionary<string, (string? Email, string FullName)> GetWriterLookup()
        {
            return _context.Users.ToDictionary(
                u => u.Id,
                u => (u.Email, $"{u.FirstName} {u.LastName}")
            );
        }



        public Dictionary<int, string> GetCategoryNames()
        {
            return _context.Categories
                .ToDictionary(c => c.Id, c => c.Name);
        }

    }
}

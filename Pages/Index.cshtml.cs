using BookManagementSystem.Data;
using BookManagementSystem.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookManagementSystem.Pages;

public class IndexModel(AppDbContext context, ILogger<IndexModel> logger) : PageModel
{
    public int TotalBooks { get; private set; }
    public int TotalStock { get; private set; }
    public int GenreCount { get; private set; }
    public List<Book> RecentBooks { get; private set; } = [];
    public string? DatabaseWarning { get; private set; }

    public async Task OnGetAsync()
    {
        try
        {
            TotalBooks = await context.Books.CountAsync();
            TotalStock = await context.Books.SumAsync(b => (int?)b.StockQuantity) ?? 0;
            GenreCount = await context.Books.Select(b => b.Genre).Distinct().CountAsync();
            RecentBooks = await context.Books
                .AsNoTracking()
                .OrderByDescending(b => b.CreatedAt)
                .ThenByDescending(b => b.Id)
                .Take(5)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not load summary data from SQL Server.");
            DatabaseWarning = "Database is not reachable yet. Run sql/CreateBooksDb.sql and verify DefaultConnection in appsettings.json.";
        }
    }
}

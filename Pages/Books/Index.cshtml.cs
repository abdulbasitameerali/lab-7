using BookManagementSystem.Data;
using BookManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookManagementSystem.Pages.Books;

public class IndexModel(AppDbContext context) : PageModel
{
    public IList<Book> Books { get; private set; } = [];
    public IList<string> Genres { get; private set; } = [];

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SelectedGenre { get; set; }

    public async Task OnGetAsync()
    {
        Genres = await context.Books
            .AsNoTracking()
            .Select(b => b.Genre)
            .Distinct()
            .OrderBy(g => g)
            .ToListAsync();

        var query = context.Books.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            var term = SearchTerm.Trim();
            query = query.Where(b =>
                b.Title.Contains(term) ||
                b.Author.Contains(term) ||
                b.Genre.Contains(term) ||
                (b.ISBN != null && b.ISBN.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(SelectedGenre))
        {
            query = query.Where(b => b.Genre == SelectedGenre);
        }

        Books = await query
            .OrderBy(b => b.Title)
            .ToListAsync();
    }
}

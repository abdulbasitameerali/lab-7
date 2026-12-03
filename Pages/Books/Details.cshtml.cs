using BookManagementSystem.Data;
using BookManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookManagementSystem.Pages.Books;

public class DetailsModel(AppDbContext context) : PageModel
{
    public Book Book { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await context.Books.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (book is null)
        {
            return NotFound();
        }

        Book = book;
        return Page();
    }
}

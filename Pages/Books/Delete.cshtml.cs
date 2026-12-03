using BookManagementSystem.Data;
using BookManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookManagementSystem.Pages.Books;

public class DeleteModel(AppDbContext context) : PageModel
{
    [BindProperty]
    public Book Book { get; set; } = default!;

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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await context.Books.FindAsync(id);
        if (book is not null)
        {
            context.Books.Remove(book);
            await context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"\"{book.Title}\" was deleted.";
        }

        return RedirectToPage("./Index");
    }
}

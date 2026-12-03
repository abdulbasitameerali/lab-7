using BookManagementSystem.Data;
using BookManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookManagementSystem.Pages.Books;

public class EditModel(AppDbContext context) : PageModel
{
    [BindProperty]
    public Book Book { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await context.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        Book = book;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var existingBook = await context.Books.FindAsync(Book.Id);
        if (existingBook is null)
        {
            return NotFound();
        }

        existingBook.Title = Book.Title;
        existingBook.Author = Book.Author;
        existingBook.Genre = Book.Genre;
        existingBook.ISBN = Book.ISBN;
        existingBook.PublicationYear = Book.PublicationYear;
        existingBook.Price = Book.Price;
        existingBook.StockQuantity = Book.StockQuantity;

        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"\"{existingBook.Title}\" was updated successfully.";
        return RedirectToPage("./Index");
    }
}

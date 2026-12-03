using BookManagementSystem.Data;
using BookManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookManagementSystem.Pages.Books;

public class CreateModel(AppDbContext context) : PageModel
{
    [BindProperty]
    public Book Book { get; set; } = new();

    public IActionResult OnGet() => Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Book.CreatedAt = DateTime.UtcNow;
        context.Books.Add(Book);
        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"\"{Book.Title}\" was added successfully.";
        return RedirectToPage("./Index");
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookManagementSystem.Models;

/// <summary>
/// Represents a book record stored in the SQL Server Books table.
/// </summary>
public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a book title.")]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter the author's name.")]
    [StringLength(100)]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please specify a genre.")]
    [StringLength(60)]
    public string Genre { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "ISBN")]
    public string? ISBN { get; set; }

    [Range(1000, 2100, ErrorMessage = "Publication year must be between 1000 and 2100.")]
    [Display(Name = "Publication Year")]
    public int? PublicationYear { get; set; }

    [Required(ErrorMessage = "Please enter a price.")]
    [Range(0.01, 10000.00, ErrorMessage = "Price must be between 0.01 and 10,000.00.")]
    [Column(TypeName = "decimal(10, 2)")]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Please enter stock quantity.")]
    [Range(0, 100000, ErrorMessage = "Stock quantity cannot be negative.")]
    [Display(Name = "Stock")]
    public int StockQuantity { get; set; } = 1;

    [Display(Name = "Added On")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

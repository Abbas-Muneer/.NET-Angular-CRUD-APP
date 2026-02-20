using System.ComponentModel.DataAnnotations;

namespace BookManager.Api.Dtos;

public sealed class UpdateBookRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Author { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[0-9-]+$", ErrorMessage = "ISBN must contain only digits and hyphens.")]
    public string Isbn { get; set; } = string.Empty;

    [Required]
    public DateOnly? PublicationDate { get; set; }
}

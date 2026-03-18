using System.ComponentModel.DataAnnotations;

namespace api.Dtos.Comment;

public class CommentDto
{
    public int Id { get; set; }
    [Required]
    [MinLength(5, ErrorMessage = "Title must be at least 5 characters long")]
    [MaxLength(50, ErrorMessage = "Title must be less than 50 characters long")]
    public string Title { get; set; } = string.Empty;
    [Required]
    [MinLength(5, ErrorMessage = "Content must be at least 5 characters long")]
    [MaxLength(500, ErrorMessage = "Content must be less than 500 characters long")]
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } =  DateTime.Now;
    public int? StockId { get; set; }
}
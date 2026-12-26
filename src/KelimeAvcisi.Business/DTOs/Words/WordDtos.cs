using System.ComponentModel.DataAnnotations;
using KelimeAvcisi.Entity.Enums;

namespace KelimeAvcisi.Business.DTOs.Words;

public class WordDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public DifficultyLevel Difficulty { get; set; }
    public bool IsActive { get; set; }
}

public class CreateWordRequestDto
{
    [Required(ErrorMessage = "Kelime metni zorunludur.")]
    public string Text { get; set; } = string.Empty;

    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Medium;
}

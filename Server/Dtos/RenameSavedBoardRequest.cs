using System.ComponentModel.DataAnnotations;

namespace Server.Dtos;

public class RenameSavedBoardRequest
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string TieuDe { get; set; } = null!;
}
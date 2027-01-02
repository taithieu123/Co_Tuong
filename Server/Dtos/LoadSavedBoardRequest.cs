using System.ComponentModel.DataAnnotations;

namespace Server.Dtos;

public class LoadSavedBoardRequest
{
    [Required]
    public string MaPhong { get; set; } = null!;
}
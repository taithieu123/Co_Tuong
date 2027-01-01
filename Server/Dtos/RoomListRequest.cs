using System.ComponentModel.DataAnnotations;

namespace Server.Dtos;

public class RoomListRequest
{
    [StringLength(100)]
    public string? TuKhoa { get; set; }

    [Range(1, 1000)]
    public int Page { get; set; } = 1;

    [Range(1, 50)]
    public int PageSize { get; set; } = 10;
}

using System.ComponentModel.DataAnnotations;
using Server.Models;

namespace Server.Dtos;

public class JoinRoomRequest
{
    [StringLength(100)]
    public string? MatKhau { get; set; }

    public BenCo? BenCoMongMuon { get; set; }
}

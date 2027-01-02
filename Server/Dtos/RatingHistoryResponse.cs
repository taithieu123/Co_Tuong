using Server.Models;

namespace Server.Dtos;

public class RatingHistoryResponse
{
    public long Id { get; set; }

    public long TranCoId { get; set; }

    public long NguoiDungId { get; set; }

    public string TenDoiThu { get; set; } = null!;

    public int DiemTruoc { get; set; }

    public int ThayDoiDiem { get; set; }

    public int DiemSau { get; set; }

    public LyDoDiem LyDo { get; set; }

    public DateTime TaoLuc { get; set; }
}
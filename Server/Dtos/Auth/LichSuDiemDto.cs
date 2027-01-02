namespace Server.Dtos.Auth;

public class LichSuDiemDto
{
    public long Id { get; set; }
    public long? TranCoId { get; set; }
    public int DiemTruoc { get; set; }
    public int ThayDoiDiem { get; set; }
    public int DiemSau { get; set; }
    public string LyDo { get; set; } = null!;
    public DateTime TaoLuc { get; set; }
}

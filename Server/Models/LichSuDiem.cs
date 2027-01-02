namespace Server.Models;

public class LichSuDiem
{
    public long Id { get; set; }
    public long NguoiDungId { get; set; }
    public long? TranCoId { get; set; }
    public int DiemTruoc { get; set; }
    public int ThayDoiDiem { get; set; }
    public int DiemSau { get; set; }
    public LyDoDiem LyDo { get; set; }
    public DateTime TaoLuc { get; set; }
}

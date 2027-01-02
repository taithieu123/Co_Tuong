namespace Server.Dtos.Common;

public class ServiceResult
{
    public bool Ok { get; protected set; }
    public int StatusCode { get; protected set; }
    public string? MaLoi { get; protected set; }
    public string? ThongBao { get; protected set; }

    public static ServiceResult Success() => new() { Ok = true, StatusCode = 200 };
    public static ServiceResult Fail(int statusCode, string maLoi, string thongBao) =>
        new() { Ok = false, StatusCode = statusCode, MaLoi = maLoi, ThongBao = thongBao };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; private set; }

    private static ServiceResult<T> Create(int statusCode, string? maLoi, string? thongBao, T? data) =>
        new() { Ok = data != null || maLoi == null, StatusCode = statusCode, MaLoi = maLoi, ThongBao = thongBao, Data = data };

    public static ServiceResult<T> Success(T data) => Create(200, null, null, data);
    public new static ServiceResult<T> Fail(int statusCode, string maLoi, string thongBao) =>
        Create(statusCode, maLoi, thongBao, default);
}

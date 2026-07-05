namespace BookingOderApi.Application.Helpers;

public static class OrderCodeGenerator
{
    private const int MaxLength = 20;

    public static string Generate()
    {
        // ORD(3) + yyyyMMddHHmmss(14) + random(3) = 20 (matches DB nvarchar(20))
        var code = $"ORD{DateTime.UtcNow:yyyyMMddHHmmss}{Random.Shared.Next(100, 999)}";

        return code.Length <= MaxLength
            ? code
            : code[..MaxLength];
    }
}

namespace AlertLab.Api;

public class Alert
{
    public int Id { get; set; }
    public required string Level { get; set; }
    public required string Message { get; set; }
    public DateTime CreatedAt { get; set; }
}

public record AlertRequest(string? Level, string? Message);

public static class AlertValidator
{
    public const int MaxMessageLength = 500;
    private static readonly string[] Levels = ["info", "warning", "error"];

    /// <summary>Возвращает текст ошибки или null, если запрос корректен.</summary>
    public static string? Validate(AlertRequest request)
    {
        if (!Levels.Contains(request.Level))
            return "level: info, warning или error";
        if (string.IsNullOrWhiteSpace(request.Message))
            return "message не должен быть пустым";
        if (request.Message.Length > MaxMessageLength)
            return $"message длиннее {MaxMessageLength} символов";
        return null;
    }
}

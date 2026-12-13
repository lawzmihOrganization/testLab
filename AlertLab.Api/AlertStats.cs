namespace AlertLab.Api;

public static class AlertStats
{
    /// <summary>Рахує кількість повідомлень кожного рівня.</summary>
    public static Dictionary<string, int> CountByLevel(IEnumerable<Alert> alerts) =>
        alerts.GroupBy(a => a.Level).ToDictionary(g => g.Key, g => g.Count());
}

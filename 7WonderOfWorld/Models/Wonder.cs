namespace _7WonderOfWorld.Models;

public enum WonderCategory
{
    ModernWonder,
    NatureWonder,
    HonoraryWonder
}

public class Wonder
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public WonderCategory Category { get; set; }

    /// <summary>
    /// Best-time-to-visit rating from 1 (avoid) to 5 (ideal), one value per month (index 0 = January).
    /// </summary>
    public int[] MonthlyRatings { get; set; } = new int[12];

    public bool IsVisited { get; set; }

    public string CategoryLabel => Category switch
    {
        WonderCategory.ModernWonder => "New Wonder of the World",
        WonderCategory.NatureWonder => "Natural Wonder",
        WonderCategory.HonoraryWonder => "Honorary Wonder",
        _ => string.Empty
    };

    public int GetRatingForMonth(int monthIndex) => MonthlyRatings[monthIndex];

    public double GetAverageRating(IEnumerable<int> monthIndexes)
    {
        var indexes = monthIndexes.Distinct().ToList();
        if (indexes.Count == 0)
            return 0;

        return indexes.Average(m => MonthlyRatings[m]);
    }
}

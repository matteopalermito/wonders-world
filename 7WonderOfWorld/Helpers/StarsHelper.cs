using _7WonderOfWorld.Models;

namespace _7WonderOfWorld.Helpers;

public static class StarsHelper
{
    public static string ToStars(int rating)
    {
        rating = Math.Clamp(rating, 0, 5);
        return new string('★', rating) + new string('☆', 5 - rating);
    }

    public static string ToStars(double rating) => ToStars((int)Math.Round(rating));
}

public class WonderResultItem
{
    public Wonder Wonder { get; }
    public double AverageRating { get; }

    public string Name => Wonder.Name;
    public string Country => Wonder.Country;
    public string CategoryLabel => Wonder.CategoryLabel;
    public string StarsText => StarsHelper.ToStars(AverageRating);

    public WonderResultItem(Wonder wonder, double averageRating)
    {
        Wonder = wonder;
        AverageRating = averageRating;
    }
}

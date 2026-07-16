using _7WonderOfWorld.Models;

namespace _7WonderOfWorld.Data;

public static class WondersData
{
    /// <summary>
    /// Ratings are approximate, based on general seasonal/climate knowledge for each destination
    /// (1 = worst time to visit, 5 = ideal time to visit). Jan..Dec order.
    /// </summary>
    public static List<Wonder> GetAll()
    {
        return new List<Wonder>
        {
            new Wonder
            {
                Id = "great-wall",
                Name = "Great Wall of China",
                Country = "China",
                Category = WonderCategory.ModernWonder,
                MonthlyRatings = new[] { 2, 2, 3, 5, 5, 4, 3, 3, 5, 5, 3, 2 }
            },
            new Wonder
            {
                Id = "petra",
                Name = "Petra",
                Country = "Jordan",
                Category = WonderCategory.ModernWonder,
                MonthlyRatings = new[] { 3, 4, 5, 5, 4, 2, 1, 1, 3, 5, 4, 3 }
            },
            new Wonder
            {
                Id = "christ-redeemer",
                Name = "Christ the Redeemer",
                Country = "Brazil",
                Category = WonderCategory.ModernWonder,
                MonthlyRatings = new[] { 4, 4, 4, 4, 3, 3, 3, 3, 3, 4, 4, 5 }
            },
            new Wonder
            {
                Id = "machu-picchu",
                Name = "Machu Picchu",
                Country = "Peru",
                Category = WonderCategory.ModernWonder,
                MonthlyRatings = new[] { 2, 2, 3, 4, 5, 5, 5, 5, 5, 4, 3, 2 }
            },
            new Wonder
            {
                Id = "chichen-itza",
                Name = "Chichen Itza",
                Country = "Mexico",
                Category = WonderCategory.ModernWonder,
                MonthlyRatings = new[] { 5, 5, 4, 4, 3, 2, 2, 2, 2, 3, 4, 5 }
            },
            new Wonder
            {
                Id = "colosseum",
                Name = "Colosseum",
                Country = "Italy",
                Category = WonderCategory.ModernWonder,
                MonthlyRatings = new[] { 3, 3, 4, 5, 5, 3, 2, 2, 4, 5, 3, 3 }
            },
            new Wonder
            {
                Id = "taj-mahal",
                Name = "Taj Mahal",
                Country = "India",
                Category = WonderCategory.ModernWonder,
                MonthlyRatings = new[] { 5, 5, 4, 3, 2, 1, 1, 1, 2, 4, 5, 5 }
            },
            new Wonder
            {
                Id = "amazon",
                Name = "Amazon Rainforest",
                Country = "Brazil/Peru",
                Category = WonderCategory.NatureWonder,
                MonthlyRatings = new[] { 3, 3, 3, 3, 4, 5, 5, 5, 5, 4, 3, 3 }
            },
            new Wonder
            {
                Id = "halong-bay",
                Name = "Ha Long Bay",
                Country = "Vietnam",
                Category = WonderCategory.NatureWonder,
                MonthlyRatings = new[] { 3, 3, 4, 5, 5, 3, 2, 2, 3, 5, 5, 4 }
            },
            new Wonder
            {
                Id = "iguazu",
                Name = "Iguazu Falls",
                Country = "Argentina/Brazil",
                Category = WonderCategory.NatureWonder,
                MonthlyRatings = new[] { 4, 4, 4, 5, 5, 4, 4, 4, 4, 5, 5, 4 }
            },
            new Wonder
            {
                Id = "jeju-island",
                Name = "Jeju Island",
                Country = "South Korea",
                Category = WonderCategory.NatureWonder,
                MonthlyRatings = new[] { 2, 2, 3, 4, 5, 4, 3, 3, 4, 5, 3, 2 }
            },
            new Wonder
            {
                Id = "komodo",
                Name = "Komodo Island",
                Country = "Indonesia",
                Category = WonderCategory.NatureWonder,
                MonthlyRatings = new[] { 3, 3, 4, 5, 5, 5, 5, 5, 5, 4, 3, 3 }
            },
            new Wonder
            {
                Id = "puerto-princesa",
                Name = "Puerto Princesa Underground River",
                Country = "Philippines",
                Category = WonderCategory.NatureWonder,
                MonthlyRatings = new[] { 5, 5, 5, 4, 3, 2, 2, 2, 2, 3, 4, 5 }
            },
            new Wonder
            {
                Id = "table-mountain",
                Name = "Table Mountain",
                Country = "South Africa",
                Category = WonderCategory.NatureWonder,
                MonthlyRatings = new[] { 5, 5, 5, 4, 3, 3, 3, 3, 4, 4, 5, 5 }
            },
            new Wonder
            {
                Id = "giza-pyramids",
                Name = "Pyramids of Giza",
                Country = "Egypt",
                Category = WonderCategory.HonoraryWonder,
                MonthlyRatings = new[] { 5, 5, 4, 4, 3, 2, 1, 1, 2, 4, 5, 5 }
            }
        };
    }
}

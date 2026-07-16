using _7WonderOfWorld.Data;
using _7WonderOfWorld.Helpers;
using _7WonderOfWorld.Services;

namespace _7WonderOfWorld
{
    public partial class MainPage : ContentPage
    {
        private readonly SettingsService _settingsService = new();

        public MainPage()
        {
            InitializeComponent();
            FromDatePicker.Date = DateTime.Today;
            ToDatePicker.Date = DateTime.Today.AddDays(7);
        }

        private void OnSearchClicked(object? sender, EventArgs e)
        {
            var from = FromDatePicker.Date ?? DateTime.Today;
            var to = ToDatePicker.Date ?? DateTime.Today;

            if (to < from)
            {
                ResultsInfoLabel.Text = "The 'To' date must be later than the 'From' date.";
                ResultsCollectionView.ItemsSource = null;
                return;
            }

            var monthIndexes = GetMonthIndexesInRange(from, to);

            var wonders = WondersData.GetAll();
            _settingsService.ApplyVisitedState(wonders);

            var results = wonders
                .Where(w => !w.IsVisited)
                .Select(w => new WonderResultItem(w, w.GetAverageRating(monthIndexes)))
                .Where(r => r.AverageRating >= 3)
                .OrderByDescending(r => r.AverageRating)
                .ToList();

            ResultsCollectionView.ItemsSource = results;
            ResultsInfoLabel.Text = results.Count > 0
                ? $"{results.Count} wonders recommended for the selected period."
                : "No wonders recommended for this period (or you've already visited them all).";
        }

        private static IEnumerable<int> GetMonthIndexesInRange(DateTime from, DateTime to)
        {
            var months = new HashSet<int>();
            var current = new DateTime(from.Year, from.Month, 1);
            var end = new DateTime(to.Year, to.Month, 1);

            while (current <= end)
            {
                months.Add(current.Month - 1);
                current = current.AddMonths(1);
            }

            return months;
        }
    }
}

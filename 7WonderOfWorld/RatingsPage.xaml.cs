using _7WonderOfWorld.Data;
using _7WonderOfWorld.Helpers;
using _7WonderOfWorld.Services;
using System.Globalization;

namespace _7WonderOfWorld;

public partial class RatingsPage : ContentPage
{
    private readonly SettingsService _settingsService = new();

    public RatingsPage()
    {
        InitializeComponent();

        MonthPicker.ItemsSource = Enumerable.Range(1, 12)
            .Select(m => CultureInfo.GetCultureInfo("en-US").DateTimeFormat.GetMonthName(m))
            .ToList();
        MonthPicker.SelectedIndex = DateTime.Today.Month - 1;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshList();
    }

    private void OnMonthChanged(object? sender, EventArgs e) => RefreshList();

    private void RefreshList()
    {
        if (MonthPicker.SelectedIndex < 0)
            return;

        var monthIndex = MonthPicker.SelectedIndex;
        var wonders = WondersData.GetAll();
        _settingsService.ApplyVisitedState(wonders);

        var items = wonders
            .Where(w => !w.IsVisited)
            .Select(w => new WonderResultItem(w, w.GetRatingForMonth(monthIndex)))
            .OrderByDescending(r => r.AverageRating)
            .ThenBy(r => r.Name)
            .ToList();

        WondersCollectionView.ItemsSource = items;
    }
}

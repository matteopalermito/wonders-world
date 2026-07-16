using _7WonderOfWorld.Data;
using _7WonderOfWorld.Helpers;
using _7WonderOfWorld.Services;

namespace _7WonderOfWorld;

public partial class SettingsPage : ContentPage
{
    private readonly SettingsService _settingsService = new();
    private List<SettingsWonderItem> _items = new();

    public SettingsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        var wonders = WondersData.GetAll();
        _settingsService.ApplyVisitedState(wonders);

        _items = wonders
            .OrderBy(w => w.Name)
            .Select(w => new SettingsWonderItem(w))
            .ToList();

        WondersCollectionView.ItemsSource = _items;
    }

    private void OnVisitedToggled(object? sender, ToggledEventArgs e)
    {
        if (sender is Switch { BindingContext: SettingsWonderItem item })
        {
            _settingsService.SetVisited(item.Wonder.Id, e.Value);
        }
    }
}

using _7WonderOfWorld.Models;

namespace _7WonderOfWorld.Helpers;

public class SettingsWonderItem
{
    public Wonder Wonder { get; }

    public bool IsVisited
    {
        get => Wonder.IsVisited;
        set => Wonder.IsVisited = value;
    }

    public SettingsWonderItem(Wonder wonder)
    {
        Wonder = wonder;
    }
}

using RSBot.Core.Components;
using Xunit;

namespace RSBot.Core.Tests;

/// <summary>
///     The filters are loaded every time a character enters the game. They were appended to the filters of the
///     previous character, so the bot could sell items the current character is supposed to keep.
/// </summary>
public class CharacterFilterTests
{
    [Fact]
    public void LoadFilters_AfterSwitchingTheCharacter_DropsThePreviousFilters()
    {
        LoadCharacter("FilterTestFirst", "SELL_1", "STORE_1", "PICK_1|False");
        LoadCharacter("FilterTestSecond", "SELL_2", "STORE_2", "PICK_2|True");

        Assert.Equal(new[] { "SELL_2" }, ShoppingManager.SellFilter);
        Assert.Equal(new[] { "STORE_2" }, ShoppingManager.StoreFilter);
        Assert.Equal(new[] { ("PICK_2", true) }, PickupManager.PickupFilter);
    }

    private static void LoadCharacter(string name, string sell, string store, string pickup)
    {
        PlayerConfig.Load(name);
        PlayerConfig.SetArray("RSBot.Shopping.Sell", new[] { sell });
        PlayerConfig.SetArray("RSBot.Shopping.Store", new[] { store });
        PlayerConfig.SetArray("RSBot.Shopping.Pickup", new[] { pickup });

        ShoppingManager.LoadFilters();
        PickupManager.LoadFilter();
    }
}

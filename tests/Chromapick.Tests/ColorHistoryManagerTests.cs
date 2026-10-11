using Chromapick.Core;
using Chromapick.Core.Models;
using Xunit;

namespace Chromapick.Tests;

public class ColorHistoryManagerTests
{
    [Fact]
    public void AddColor_AddsToTop_AndNormalizesHex()
    {
        var manager = new ColorHistoryManager(maxHistorySize: 5);
        var item = manager.AddColor("#ff5733");

        Assert.Single(manager.Items);
        Assert.Equal("#FF5733", item.Hex);
        Assert.Equal("#FF5733", manager.Items[0].Hex);
    }

    [Fact]
    public void AddColor_ExistingHex_MovesToTopWithoutDuplicates()
    {
        var manager = new ColorHistoryManager(maxHistorySize: 5);
        manager.AddColor("#111111");
        manager.AddColor("#222222");
        manager.AddColor("#111111"); // duplicate re-add

        Assert.Equal(2, manager.Items.Count);
        Assert.Equal("#111111", manager.Items[0].Hex);
        Assert.Equal("#222222", manager.Items[1].Hex);
    }

    [Fact]
    public void AddColor_RespectsMaxHistorySize()
    {
        var manager = new ColorHistoryManager(maxHistorySize: 3);
        manager.AddColor("#111111");
        manager.AddColor("#222222");
        manager.AddColor("#333333");
        manager.AddColor("#444444");

        Assert.Equal(3, manager.Items.Count);
        Assert.Equal("#444444", manager.Items[0].Hex);
        Assert.DoesNotContain(manager.Items, i => i.Hex == "#111111");
    }

    [Fact]
    public void ToggleFavorite_TogglesFlag()
    {
        var manager = new ColorHistoryManager();
        var item = manager.AddColor("#FFFFFF");

        Assert.False(item.IsFavorite);
        var toggled = manager.ToggleFavorite(item.Id);
        Assert.True(toggled);
        Assert.True(manager.Items[0].IsFavorite);
        Assert.Single(manager.Favorites);
    }

    [Fact]
    public void ClearNonFavorites_RetainsOnlyFavorites()
    {
        var manager = new ColorHistoryManager();
        var i1 = manager.AddColor("#111111");
        var i2 = manager.AddColor("#222222");
        manager.ToggleFavorite(i1.Id);

        manager.ClearNonFavorites();

        Assert.Single(manager.Items);
        Assert.Equal("#111111", manager.Items[0].Hex);
    }
}

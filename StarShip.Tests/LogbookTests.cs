using StarShip.Domain.Enums;
using StarShip.Domain.Models.Ships;

namespace StarShip.Tests;

public class LogbookTests
{
    // --- 4.1 Append ---

    [Fact]
    public void Append_ShouldKeepActor_WhenEntriesAreCopied()
    {
        // Given
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        var rioGrande = new RescueShip("Rio Grande", TestData.Home);
        xhosa.SendDistressSignal("Warpkern überhitzt");

        // When
        rioGrande.Logbook.Append(xhosa.Logbook);

        // Then
        Assert.Equal(1, rioGrande.Logbook.Count);
        Assert.Equal("Xhosa", rioGrande.Logbook.Last?.Actor);
    }

    // --- 4.6 LastOf ---

    [Fact]
    public void LastOf_ShouldReturnNull_WhenTypeHasNoEntry()
    {
        // Given
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        xhosa.SendDistressSignal("Warpkern überhitzt");

        // When
        var lastRescue = xhosa.Logbook.LastOf(LogType.Rescue);

        // Then
        Assert.Null(lastRescue);
    }
}

using StarShip.Domain.Enums;
using StarShip.Domain.Models;
using StarShip.Domain.Models.Shared;
using StarShip.Domain.Models.Ships;

namespace StarShip.Tests;

public class RescueShipTests
{
    // --- 4.2 Rescue ---

    [Fact]
    public void Rescue_ShouldTakeOverCrewAndClearSignal_WhenAllRulesHold()
    {
        // Given: beide Schiffe im All an derselben Stelle, die Xhosa in Not
        var ds9 = TestData.Station();
        var xhosa = TestData.InSpace(ds9, new CargoShip("Xhosa", TestData.Home, 100));
        var rioGrande = TestData.InSpace(ds9, new RescueShip("Rio Grande", TestData.Home));
        xhosa.SendDistressSignal("Warpkern überhitzt");

        // When
        rioGrande.Rescue(xhosa, ds9);

        // Then
        Assert.Equal(0, xhosa.CrewCount);
        Assert.Equal(5, rioGrande.CrewCount);
        Assert.Null(xhosa.Distress);
        Assert.Equal(LogType.Rescue, rioGrande.Logbook.Last?.Type);
    }

    [Fact]
    public void Rescue_ShouldThrow_WhenShipsAreNotAtTheSamePosition()
    {
        // Given: die Xhosa treibt 15 Lichtjahre entfernt
        var ds9 = TestData.Station();
        var xhosa = TestData.InSpace(ds9, new CargoShip("Xhosa", TestData.Home, 100));
        xhosa.WarpTo(new Coordinate(115, 200));
        xhosa.SendDistressSignal("Warpkern überhitzt");
        var rioGrande = TestData.InSpace(ds9, new RescueShip("Rio Grande", TestData.Home));

        // When / Then
        Assert.Throws<StarshipException>(() => rioGrande.Rescue(xhosa, ds9));
        Assert.Equal(2, xhosa.CrewCount);       // niemand hat gewechselt
        Assert.Equal(3, rioGrande.CrewCount);
    }

    // --- 4.5 Scan ---

    [Fact]
    public void Scan_ShouldReturnOnlyShipsInDistress_WhenShipIsRescueShip()
    {
        // Given
        var rioGrande = new RescueShip("Rio Grande", TestData.Home);
        var xhosa = new CargoShip("Xhosa", new Coordinate(110, 200), 100);
        var bokNor = new CargoShip("Bok'Nor", new Coordinate(105, 200), 60);
        xhosa.SendDistressSignal("Warpkern überhitzt");
        List<BaseShip> fleet = [rioGrande, xhosa, bokNor];

        // When
        var found = rioGrande.Scan(fleet).ToList();

        // Then
        Assert.Single(found);
        Assert.Equal(xhosa, found[0]);
    }
}

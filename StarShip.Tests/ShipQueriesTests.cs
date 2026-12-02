using StarShip.Domain.Models.Queries;
using StarShip.Domain.Models.Shared;
using StarShip.Domain.Models.Ships;

namespace StarShip.Tests;

public class ShipQueriesTests
{
    // --- 2.10 ---

    [Fact]
    public void ReadyToLaunch_ShouldReturnXhosa_WhenOnlyXhosaIsReady()
    {
        // Given
        var ds9 = TestData.Station();
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        var bokNor = new CargoShip("Bok'Nor", TestData.Home, 60);
        TestData.MakeReady(ds9, xhosa);
        ds9.Dock(bokNor);
        List<BaseShip> fleet = [xhosa, bokNor];

        // When
        var ready = fleet.ReadyToLaunch();

        // Then
        Assert.Equal("Xhosa", Assert.Single(ready));
    }

    [Fact]
    public void AllDocked_ShouldBeTrue_WhenFleetIsEmpty()
    {
        // Given
        List<BaseShip> fleet = [];

        // When
        bool allDocked = fleet.AllDocked();

        // Then
        Assert.True(allDocked);
    }

    [Fact]
    public void TotalFuelByType_ShouldReturnEmpty_WhenFleetIsEmpty()
    {
        // Given
        List<BaseShip> fleet = [];

        // When
        var fuel = fleet.TotalFuelByType();

        // Then
        Assert.Empty(fuel);
    }

    // --- 3.2 ---

    [Fact]
    public void AnyInDistress_ShouldBeTrue_WhenOneShipSentASignal()
    {
        // Given
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        var bokNor = new CargoShip("Bok'Nor", TestData.Home, 60);
        xhosa.SendDistressSignal("Warpkern überhitzt");
        List<BaseShip> fleet = [xhosa, bokNor];

        // When
        bool anyInDistress = fleet.AnyInDistress();

        // Then
        Assert.True(anyInDistress);
    }

    [Fact]
    public void Nearest_ShouldReturnNull_WhenFleetIsEmpty()
    {
        // Given
        List<BaseShip> fleet = [];

        // When
        var nearest = fleet.Nearest(TestData.Home);

        // Then
        Assert.Null(nearest);
    }

    [Fact]
    public void Farthest_ShouldReturnXhosa_WhenXhosaIsAtTarget()
    {
        // Given
        var xhosa = new CargoShip("Xhosa", new Coordinate(145, 200), 100);
        var bokNor = new CargoShip("Bok'Nor", TestData.Home, 60);
        List<BaseShip> fleet = [xhosa, bokNor];

        // When
        var farthest = fleet.Farthest(TestData.Home);

        // Then
        Assert.Equal(xhosa, farthest);
    }

    // --- 4.3 ---

    [Fact]
    public void WithinRange_ShouldIncludeShip_WhenDistanceEqualsRange()
    {
        // Given: genau 20 Lichtjahre entfernt
        var xhosa = new CargoShip("Xhosa", new Coordinate(120, 200), 100);
        List<BaseShip> fleet = [xhosa];

        // When
        var inRange = fleet.WithinRange(TestData.Home, 20);

        // Then
        Assert.Contains(xhosa, inRange);
    }

    // --- 5.1 ---

    [Fact]
    public void Oldest_ShouldReturnNull_WhenFleetIsEmpty()
    {
        // Given
        List<BaseShip> fleet = [];

        // When
        var oldest = fleet.Oldest();

        // Then
        Assert.Null(oldest);
    }

    [Fact]
    public void PerBuildYear_ShouldReturnThreeYears_WhenAllShipsDiffer()
    {
        // Given
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100) { BuiltAt = new DateOnly(2360, 5, 12) };
        var bokNor = new CargoShip("Bok'Nor", TestData.Home, 60) { BuiltAt = new DateOnly(2355, 7, 1) };
        var rioGrande = new RescueShip("Rio Grande", TestData.Home) { BuiltAt = new DateOnly(2369, 11, 20) };
        List<BaseShip> fleet = [xhosa, bokNor, rioGrande];

        // When
        var years = fleet.PerBuildYear();

        // Then
        Assert.Equal(3, years.Count);
        Assert.Equal(new YearCount(2355, 1), years[0]);
    }
}

using StarShip.Domain.Enums;
using StarShip.Domain.Models;
using StarShip.Domain.Models.Shared;
using StarShip.Domain.Models.Ships;
using StarShip.Domain.Models.Stations;

namespace StarShip.Tests;

public class BaseShipTests
{
    // --- 1.5 AttachTo ---

    [Fact]
    public void AttachTo_ShouldThrow_WhenStationDoesNotListTheShip()
    {
        // Given
        var ds9 = TestData.Station();
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);

        // When / Then
        Assert.Throws<StarshipException>(() => xhosa.AttachTo(ds9));
        Assert.Null(xhosa.Station);
    }

    // --- 1.7 AddFuel ---

    [Fact]
    public void AddFuel_ShouldThrow_WhenWarpCoreWouldOverflow()
    {
        // Given
        var ds9 = TestData.Station();
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        ds9.Dock(xhosa);
        xhosa.AddFuel(8);

        // When / Then
        Assert.Throws<StarshipException>(() => xhosa.AddFuel(3));
        Assert.Equal(8, xhosa.Fuel);
    }

    // --- 1.10 Queries ---

    [Fact]
    public void Status_ShouldBeInSpace_WhenShipHasNoStation()
    {
        // Given
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);

        // When
        var status = xhosa.Status;

        // Then
        Assert.Equal(ShipStatus.InSpace, status);
    }

    [Fact]
    public void Readiness_ShouldBeNeedsCrew_WhenCaptainIsMissing()
    {
        // Given
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        xhosa.Board(CrewMember.Pilot("Nog"));

        // When
        var readiness = xhosa.Readiness;

        // Then
        Assert.Equal(Readiness.NeedsCrew, readiness);
    }

    [Fact]
    public void MissingRoles_ShouldReturnCaptainAndPilot_WhenShipHasNoCrew()
    {
        // Given
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);

        // When
        var missing = xhosa.MissingRoles();

        // Then
        Assert.Equal(2, missing.Count);
        Assert.Contains(CrewRole.Captain, missing);
        Assert.Contains(CrewRole.Pilot, missing);
    }

    [Fact]
    public void MissingRoles_ShouldReturnOnlyPilot_WhenOnlyKiraIsOnBoard()
    {
        // Given
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        xhosa.Board(CrewMember.Captain("Kira"));

        // When
        var missing = xhosa.MissingRoles();

        // Then
        Assert.Single(missing);
        Assert.Contains(CrewRole.Pilot, missing);
    }

    // --- 2.3 Board ---

    [Fact]
    public void Board_ShouldThrow_WhenShipIsFull()
    {
        // Given
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        for (int i = 1; i <= BaseShip.MaxCrew; i++)
            xhosa.Board(CrewMember.Engineer($"Engineer {i}"));

        // When / Then
        Assert.Throws<StarshipException>(() => xhosa.Board(CrewMember.Captain("Kira")));
    }

    // --- 2.6 Launch ---

    [Fact]
    public void Launch_ShouldUndock_WhenShipIsReady()
    {
        // Given
        var ds9 = TestData.Station();
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        TestData.MakeReady(ds9, xhosa);

        // When
        xhosa.Launch();

        // Then
        Assert.False(xhosa.IsDocked);
        Assert.DoesNotContain(xhosa, ds9.Ships);
        Assert.Equal(ShipStatus.InSpace, xhosa.Status);
    }

    [Fact]
    public void Launch_ShouldThrow_WhenCaptainIsMissing()
    {
        // Given
        var ds9 = TestData.Station();
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        ds9.Dock(xhosa);
        ds9.Refuel(xhosa);
        xhosa.Board(CrewMember.Pilot("Nog"));

        // When
        var ex = Assert.Throws<StarshipException>(() => xhosa.Launch());

        // Then
        Assert.Contains("Captain", ex.Message);
        Assert.True(xhosa.IsDocked);
    }

    // --- 2.8 WarpTo ---

    [Fact]
    public void WarpTo_ShouldMoveWarpRangeAndBurnOneFuel_WhenTargetIsFar()
    {
        // Given
        var ds9 = TestData.Station();
        var xhosa = TestData.InSpace(ds9, new CargoShip("Xhosa", TestData.Home, 100));

        // When
        xhosa.WarpTo(new Coordinate(145, 200));

        // Then
        Assert.Equal(new Coordinate(115, 200), xhosa.Position);
        Assert.Equal(BaseShip.MaxFuel - 1, xhosa.Fuel);
    }

    [Fact]
    public void WarpTo_ShouldThrow_WhenFuelDoesNotReachTarget()
    {
        // Given: 10 Antimaterie reichen für 150 Lichtjahre, das Ziel ist 300 entfernt
        var ds9 = TestData.Station();
        var xhosa = TestData.InSpace(ds9, new CargoShip("Xhosa", TestData.Home, 100));
        var farAway = new Coordinate(400, 200);

        // When / Then
        Assert.Throws<StarshipException>(() => xhosa.WarpTo(farAway));
        Assert.Equal(TestData.Home, xhosa.Position);
    }

    // --- 3.1 SendDistressSignal ---

    [Fact]
    public void SendDistressSignal_ShouldSetStatusDistress_WhenShipIsInSpace()
    {
        // Given
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);

        // When
        xhosa.SendDistressSignal("Warpkern überhitzt");

        // Then
        Assert.Equal(ShipStatus.Distress, xhosa.Status);
        Assert.Equal("Warpkern überhitzt", xhosa.Distress?.Reason);
    }

    [Fact]
    public void SendDistressSignal_ShouldThrow_WhenShipIsDocked()
    {
        // Given
        var ds9 = TestData.Station();
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        ds9.Dock(xhosa);

        // When / Then
        Assert.Throws<StarshipException>(() => xhosa.SendDistressSignal("Warpkern überhitzt"));
        Assert.Null(xhosa.Distress);
    }
}

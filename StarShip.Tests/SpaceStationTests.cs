using StarShip.Domain.Enums;
using StarShip.Domain.Models;
using StarShip.Domain.Models.Shared;
using StarShip.Domain.Models.Ships;
using StarShip.Domain.Models.Stations;

namespace StarShip.Tests;

public class SpaceStationTests
{
    // --- 1.2 AddCrew ---

    [Fact]
    public void AddCrew_ShouldIncreaseCrewCount_WhenMemberIsNew()
    {
        // Given
        var ds9 = new SpaceStation("Deep Space 9", new Coordinate(100, 200));

        // When
        ds9.AddCrew(new CrewMember("Kira", CrewRole.Captain));

        // Then
        Assert.Equal(1, ds9.CrewCount);
        Assert.Equal(LogType.Crew, ds9.Logbook.Last?.Type);
    }

    [Fact]
    public void AddCrew_ShouldThrow_WhenMemberIsAlreadyInPool()
    {
        // Given
        var ds9 = new SpaceStation("Deep Space 9", new Coordinate(100, 200));
        var kira = new CrewMember("Kira", CrewRole.Captain);
        ds9.AddCrew(kira);

        // When / Then
        Assert.Throws<StarshipException>(() => ds9.AddCrew(kira));
    }

    // --- 1.3 Supply ---

    [Fact]
    public void Supply_ShouldIncreaseFuelPool_WhenAmountIsPositive()
    {
        // Given
        var ds9 = new SpaceStation("Deep Space 9", TestData.Home);

        // When
        ds9.Supply(40);

        // Then
        Assert.Equal(40, ds9.FuelPool);
        Assert.Equal(LogType.Fuel, ds9.Logbook.Last?.Type);
    }

    [Fact]
    public void Supply_ShouldThrow_WhenAmountIsZero()
    {
        // Given
        var ds9 = new SpaceStation("Deep Space 9", TestData.Home);

        // When / Then
        Assert.Throws<ArgumentOutOfRangeException>(() => ds9.Supply(0));
    }

    // --- 1.6 Dock ---

    [Fact]
    public void Dock_ShouldSetBothSides_WhenShipIsInSpace()
    {
        // Given
        var ds9 = TestData.Station();
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);

        // When
        ds9.Dock(xhosa);

        // Then
        Assert.Contains(xhosa, ds9.Ships);
        Assert.Equal(ds9, xhosa.Station);
    }

    [Fact]
    public void Dock_ShouldThrow_WhenShipIsAlreadyDocked()
    {
        // Given
        var ds9 = TestData.Station();
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        ds9.Dock(xhosa);

        // When / Then
        Assert.Throws<StarshipException>(() => ds9.Dock(xhosa));
    }

    // --- 1.8 Refuel ---

    [Fact]
    public void Refuel_ShouldFillWarpCore_WhenStationHasEnoughFuel()
    {
        // Given
        var ds9 = TestData.Station(40);
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        ds9.Dock(xhosa);

        // When
        ds9.Refuel(xhosa);

        // Then
        Assert.Equal(BaseShip.MaxFuel, xhosa.Fuel);
        Assert.Equal(30, ds9.FuelPool);
    }

    [Fact]
    public void Refuel_ShouldThrow_WhenPoolIsTooSmall()
    {
        // Given
        var ds9 = TestData.Station(5);
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        ds9.Dock(xhosa);

        // When / Then
        Assert.Throws<StarshipException>(() => ds9.Refuel(xhosa));
    }

    // --- 1.9 Queries ---

    [Fact]
    public void CrewCountByRole_ShouldReturnTwo_WhenTwoPilotsAreInPool()
    {
        // Given
        var ds9 = TestData.Station();
        ds9.AddCrew(CrewMember.Pilot("Nog"));
        ds9.AddCrew(CrewMember.Pilot("Dax"));
        ds9.AddCrew(CrewMember.Captain("Kira"));

        // When
        int pilots = ds9.CrewCountByRole(CrewRole.Pilot);

        // Then
        Assert.Equal(2, pilots);
    }

    [Fact]
    public void CrewCountPerRole_ShouldReturnFourGroups_WhenPoolHasAllRoles()
    {
        // Given
        var ds9 = TestData.Station();
        ds9.AddCrew(CrewMember.Medic("Bashir"));
        ds9.AddCrew(CrewMember.Captain("Kira"));
        ds9.AddCrew(CrewMember.Engineer("Rom"));
        ds9.AddCrew(CrewMember.Pilot("Nog"));

        // When
        var groups = ds9.CrewCountPerRole();

        // Then
        Assert.Equal(4, groups.Count);
        Assert.Equal(CrewRole.Captain, groups[0].Role);
    }

    // --- 2.4 AssignCrew ---

    [Fact]
    public void AssignCrew_ShouldBoardCaptainAndPilot_WhenPoolHasBoth()
    {
        // Given
        var ds9 = TestData.Station();
        ds9.AddCrew(CrewMember.Captain("Kira"));
        ds9.AddCrew(CrewMember.Pilot("Nog"));
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        ds9.Dock(xhosa);

        // When
        ds9.AssignCrew(xhosa);

        // Then
        Assert.Equal(2, xhosa.CrewCount);
        Assert.Equal(0, ds9.CrewCount);
        Assert.True(xhosa.HasRequiredRoles);
    }

    [Fact]
    public void AssignCrew_ShouldThrow_WhenPoolHasNoPilot()
    {
        // Given
        var ds9 = TestData.Station();
        ds9.AddCrew(CrewMember.Captain("Kira"));
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        ds9.Dock(xhosa);

        // When / Then
        Assert.Throws<StarshipException>(() => ds9.AssignCrew(xhosa));
        Assert.Equal(0, xhosa.CrewCount);      // niemand ging an Bord
        Assert.Equal(1, ds9.CrewCount);        // Kira wartet noch im Pool
    }

    // --- 5.2 Queries ---

    [Fact]
    public void AllShipsReady_ShouldBeFalse_WhenOneShipNeedsCrew()
    {
        // Given
        var ds9 = TestData.Station();
        var xhosa = new CargoShip("Xhosa", TestData.Home, 100);
        var bokNor = new CargoShip("Bok'Nor", TestData.Home, 60);
        TestData.MakeReady(ds9, xhosa);
        ds9.Dock(bokNor);

        // When
        bool allReady = ds9.AllShipsReady();

        // Then
        Assert.False(allReady);
    }

    [Fact]
    public void AnyShipReady_ShouldBeFalse_WhenDockIsEmpty()
    {
        // Given
        var ds9 = TestData.Station();

        // When
        bool anyReady = ds9.AnyShipReady();

        // Then
        Assert.False(anyReady);
    }
}

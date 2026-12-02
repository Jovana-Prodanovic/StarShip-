using StarShip.Domain.Models.Shared;
using StarShip.Domain.Models.Ships;
using StarShip.Domain.Models.Stations;

namespace StarShip.Tests;

/// <summary>Kleine Helfer, damit jeder Test nur das Wichtige zeigt.</summary>
public static class TestData
{
    public static readonly Coordinate Home = new(100, 200);

    public static SpaceStation Station(int fuel = 100)
    {
        var ds9 = new SpaceStation("Deep Space 9", Home);
        if (fuel > 0) ds9.Supply(fuel);
        return ds9;
    }

    /// <summary>Docks the ship, gives it captain and pilot (and medic) and a full warp core.</summary>
    public static void MakeReady(SpaceStation ds9, BaseShip ship)
    {
        ds9.AddCrew(CrewMember.Captain($"Captain {ship.Name}"));
        ds9.AddCrew(CrewMember.Pilot($"Pilot {ship.Name}"));
        ds9.AddCrew(CrewMember.Medic($"Medic {ship.Name}"));
        if (!ship.IsDocked) ds9.Dock(ship);
        ds9.AssignCrew(ship);
        ds9.Refuel(ship);
    }

    /// <summary>A ready ship that has left the station and is in space at Home.</summary>
    public static T InSpace<T>(SpaceStation ds9, T ship) where T : BaseShip
    {
        MakeReady(ds9, ship);
        ship.Launch();
        return ship;
    }
}

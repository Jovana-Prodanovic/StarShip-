using StarShip.Domain.Enums;
using StarShip.Domain.Models.Entities;
using StarShip.Domain.Models.Queries;
using StarShip.Domain.Models.Shared;
using StarShip.Domain.Models.Ships;

namespace StarShip.Domain.Models.Stations;

public class SpaceStation : BaseEntity
{
    // --- Constants ---

    public const int MaxDocks = 10;

    // --- Fields ---

    private readonly List<BaseShip> _ships = [];         // Invariante: höchstens MaxDocks, kein Schiff doppelt
    private readonly List<CrewMember> _crewPool = [];    // Invariante: niemand doppelt

    // --- Props ---

    public int FuelPool { get; private set; }            // Invariante: nie negativ

    // --- Queries ---

    public IReadOnlyList<BaseShip> Ships => _ships.AsReadOnly();
    public IReadOnlyList<CrewMember> CrewPool => _crewPool.AsReadOnly();
    public int CrewCount => _crewPool.Count;

    // 1.9 Queries
    public int ShipCount => _ships.Count;

    public int CrewCountByRole(CrewRole role) =>
        _crewPool.Count(c => c.Role == role);

    public IReadOnlyList<string> CrewNames() =>
        _crewPool.Select(c => c.Name).ToList();

    public IReadOnlyList<RoleCount> CrewCountPerRole() =>
        _crewPool
            .GroupBy(c => c.Role)
            .Select(g => new RoleCount(g.Key, g.Count()))
            .OrderBy(r => r.Role)
            .ToList();

    // 5.2 Queries
    public bool AllShipsReady() =>
        _ships.All(s => s.Readiness == Readiness.Ready);

    public bool AnyShipReady() =>
        _ships.Any(s => s.Readiness == Readiness.Ready);

    public IReadOnlyList<TypeCount> ShipCountByType() =>
        _ships
            .GroupBy(s => s.GetType().Name)
            .Select(g => new TypeCount(g.Key, g.Count()))
            .ToList();

    // --- Ctor ---

    public SpaceStation(string name, Coordinate position) : base(name, position)
    {
    }

    // --- Business Methods ---

    // 1.1 AddCrew
    /// <summary>Adds a crew member to the crew pool of the station.</summary>
    public void AddCrew(CrewMember member)
    {
        // Guard: member must not be null
        ArgumentNullException.ThrowIfNull(member);

        // Business Rule: not in the pool yet
        Rules.Require(!_crewPool.Contains(member), $"{member.Name} ist schon im Pool von {Name}.");

        // Business Logic: add the member to the pool
        _crewPool.Add(member);

        // Audit Log
        Logbook.Add(LogType.Crew, $"{member} im Pool");
    }

    // 1.3 Supply
    public void Supply(int amount)
    {
        // Guard
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

        // Business Logic
        FuelPool += amount;

        // Audit Log
        Logbook.Add(LogType.Fuel, $"{amount} Einheiten Antimaterie geliefert");
    }

    // 1.6 Dock
    public void Dock(BaseShip ship)
    {
        // Guard
        ArgumentNullException.ThrowIfNull(ship);

        // Business Rules
        Rules.Require(ShipCount < MaxDocks, "Kein Pylon frei.");
        Rules.Require(!_ships.Contains(ship), $"{ship.Name} ist schon an {Name} angedockt.");
        Rules.Require(ship.Position == Position, $"{ship.Name} ist nicht bei {Name}.");
        Rules.Require(!ship.IsDocked, $"{ship.Name} ist schon angedockt.");

        // Business Logic: parent first, then child
        _ships.Add(ship);
        ship.AttachTo(this);

        // Audit Log
        Logbook.Add(LogType.Docking, $"{ship.Name} angedockt");
    }

    // 1.6 Undock
    public void Undock(BaseShip ship)
    {
        // Guard
        ArgumentNullException.ThrowIfNull(ship);

        // Business Rule
        Rules.Require(_ships.Contains(ship), $"{ship.Name} ist nicht an {Name} angedockt.");

        // Business Logic: reverse order
        _ships.Remove(ship);
        ship.Detach();

        // Audit Log
        Logbook.Add(LogType.Docking, $"{ship.Name} abgedockt");
    }

    // 1.8 Refuel
    public void Refuel(BaseShip ship)
    {
        // Guard
        ArgumentNullException.ThrowIfNull(ship);

        // Business Rules
        Rules.Require(_ships.Contains(ship), $"{ship.Name} ist nicht an {Name} angedockt.");
        Rules.Require(ship.Fuel < BaseShip.MaxFuel, $"Warpkern von {ship.Name} ist schon voll.");
        int missing = BaseShip.MaxFuel - ship.Fuel;
        Rules.Require(FuelPool >= missing, $"Pool von {Name} hat nur {FuelPool}, gebraucht werden {missing}.");

        // Business Logic
        ship.AddFuel(missing);
        FuelPool -= missing;

        // Audit Log
        Logbook.Add(LogType.Fuel, $"{ship.Name} geladen mit {missing}, Pool {FuelPool}");
    }

    // 2.4 AssignCrew
    public void AssignCrew(BaseShip ship)
    {
        // Guard
        ArgumentNullException.ThrowIfNull(ship);

        // Business Rules
        Rules.Require(_ships.Contains(ship), $"{ship.Name} ist nicht an {Name} angedockt.");
        var selected = SelectMissingCrew(ship);
        int needed = ship.RequiredRoles.Sum(r => Math.Max(0, r.Value - ship.Crew.Count(c => c.Role == r.Key)));
        Rules.Require(selected.Count == needed,
            $"Pool von {Name} hat nicht alle Rollen für {ship.Name}: {string.Join(", ", ship.MissingRoles())}");
        Rules.Require(ship.CrewCount + selected.Count <= BaseShip.MaxCrew, $"{ship.Name} hat nicht genug Sitze.");

        // Business Logic: first check everything, then change
        foreach (var member in selected)
        {
            ship.Board(member);
            _crewPool.Remove(member);
        }

        // Audit Log
        Logbook.Add(LogType.Crew, $"{selected.Count} Personen an {ship.Name} zugeteilt");
    }

    // 2.4 UnassignCrew
    public void UnassignCrew(BaseShip ship)
    {
        // Guard
        ArgumentNullException.ThrowIfNull(ship);

        // Business Rule
        Rules.Require(_ships.Contains(ship), $"{ship.Name} ist nicht an {Name} angedockt.");

        // Business Logic
        var crew = ship.Crew.ToList();
        foreach (var member in crew)
        {
            ship.Unboard(member);
            _crewPool.Add(member);
        }

        // Audit Log
        Logbook.Add(LogType.Crew, $"{crew.Count} Personen von {ship.Name} zurück im Pool");
    }

    // --- 1.14 Report ---

    /// <summary>Describes the station as a block of lines.</summary>
    public string Report() =>
        $"""
        {Name} (SpaceStation)
          {"Position",-12}{Position}
          {"Fuel Pool",-12}{FuelPool}
          {"Docks",-12}{ShipCount}/{MaxDocks}: {NamesOrDash(Ships.Select(s => s.Name))}
          {"Crew Pool",-12}{CrewCount}: {NamesOrDash(CrewPool.Select(c => c.ToString()))}
        """;

    // --- Helpers ---

    /// <summary>Picks the missing crew from the pool, in pool order.</summary>
    private List<CrewMember> SelectMissingCrew(BaseShip ship)
    {
        var stillNeeded = ship.RequiredRoles.ToDictionary(
            r => r.Key,
            r => r.Value - ship.Crew.Count(c => c.Role == r.Key));

        var selected = new List<CrewMember>();
        foreach (var member in _crewPool)
        {
            if (stillNeeded.TryGetValue(member.Role, out int n) && n > 0)
            {
                selected.Add(member);
                stillNeeded[member.Role] = n - 1;
            }
        }
        return selected;
    }

    private static string NamesOrDash(IEnumerable<string> names)
    {
        var list = names.ToList();
        return list.Count == 0 ? "-" : string.Join(", ", list);
    }
}

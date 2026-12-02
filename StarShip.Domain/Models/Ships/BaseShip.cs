using StarShip.Domain.Enums;
using StarShip.Domain.Models.Entities;
using StarShip.Domain.Models.Queries;
using StarShip.Domain.Models.Shared;
using StarShip.Domain.Models.Stations;

namespace StarShip.Domain.Models.Ships;

public abstract class BaseShip : BaseEntity
{
    // --- Constants ---

    public const int MaxFuel = 10;
    public const int MaxCrew = 6;
    public const int WarpRange = 15;
    public const int SensorRange = 20;
    public const int FuelPerWarp = 1;

    // --- Fields ---

    private readonly List<CrewMember> _crew = [];          // Invariante: höchstens MaxCrew, niemand doppelt

    // --- Props ---

    public IReadOnlyDictionary<CrewRole, int> RequiredRoles { get; }
    public int Fuel { get; private set; }
    public DistressSignal? Distress { get; private set; }
    public SpaceStation? Station { get; private set; }

    // --- Queries ---

    public IReadOnlyList<CrewMember> Crew => _crew.AsReadOnly();
    public int CrewCount => _crew.Count;
    public bool IsDocked => Station is not null;

    // 1.10 HasRequiredRoles
    public bool HasRequiredRoles =>
        RequiredRoles.All(r => _crew.Count(c => c.Role == r.Key) >= r.Value);

    // 1.10 MissingRoles
    public IReadOnlySet<CrewRole> MissingRoles() =>
        RequiredRoles
            .Where(r => _crew.Count(c => c.Role == r.Key) < r.Value)
            .Select(r => r.Key)
            .ToHashSet();

    // 1.10 Status
    public ShipStatus Status => this switch
    {
        { Distress: not null } => ShipStatus.Distress,
        { Station: null } => ShipStatus.InSpace,
        _ => ShipStatus.Docked
    };

    // 1.10 Readiness
    public Readiness Readiness => this switch
    {
        { HasRequiredRoles: false } => Readiness.NeedsCrew,
        { Fuel: < MaxFuel } => Readiness.NeedsFuel,
        _ => Readiness.Ready
    };

    // --- Ctor ---

    protected BaseShip(string name, Coordinate position, IReadOnlyDictionary<CrewRole, int> requiredRoles)
        : base(name, position)
    {
        // Guard: roles not null, a captain is required, all required roles fit on board
        ArgumentNullException.ThrowIfNull(requiredRoles);
        ArgumentOutOfRangeException.ThrowIfLessThan(requiredRoles.GetValueOrDefault(CrewRole.Captain), 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(requiredRoles.Values.Sum(), MaxCrew);

        RequiredRoles = requiredRoles;
    }

    // --- Business Methods ---

    // 1.5 AttachTo
    public void AttachTo(SpaceStation station)
    {
        // Guard
        ArgumentNullException.ThrowIfNull(station);

        // Business Rules
        Rules.Require(!IsDocked, $"{Name} ist schon angedockt.");
        Rules.Require(station.Ships.Contains(this), $"{station.Name} listet {Name} nicht.");

        // Business Logic
        Station = station;

        // Audit Log
        Logbook.Add(LogType.Docking, $"An {station.Name} angedockt");
    }

    // 1.5 Detach
    public void Detach()
    {
        // Business Rules
        var station = Station ?? throw new StarshipException($"{Name} ist nicht angedockt.");
        Rules.Require(!station.Ships.Contains(this), $"{station.Name} listet {Name} noch.");

        // Business Logic
        Station = null;

        // Audit Log
        Logbook.Add(LogType.Docking, $"Von {station.Name} abgedockt");
    }

    // 1.7 AddFuel
    public void AddFuel(int amount)
    {
        // Guard
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

        // Business Rules
        Rules.Require(IsDocked, $"{Name} tankt nur im Dock.");
        Rules.Require(Fuel + amount <= MaxFuel, $"Warpkern von {Name} würde überlaufen.");

        // Business Logic
        Fuel += amount;

        // Audit Log
        Logbook.Add(LogType.Fuel, $"{amount} Antimaterie geladen, Antimaterie {Fuel}/{MaxFuel}");
    }

    // 2.3 Board
    public void Board(CrewMember member)
    {
        // Guard
        ArgumentNullException.ThrowIfNull(member);

        // Business Rules
        Rules.Require(CrewCount < MaxCrew, $"{Name} ist voll.");
        Rules.Require(!_crew.Contains(member), $"{member.Name} ist schon an Bord von {Name}.");

        // Business Logic
        _crew.Add(member);

        // Audit Log
        Logbook.Add(LogType.Crew, $"{member} an Bord");
    }

    // 2.3 Unboard
    public void Unboard(CrewMember member)
    {
        // Guard
        ArgumentNullException.ThrowIfNull(member);

        // Business Rule
        Rules.Require(_crew.Contains(member), $"{member.Name} ist nicht an Bord von {Name}.");

        // Business Logic
        _crew.Remove(member);

        // Audit Log
        Logbook.Add(LogType.Crew, $"{member} von Bord");
    }

    // 2.6 Launch
    public void Launch()
    {
        // Business Rules
        var station = Station ?? throw new StarshipException($"{Name} ist nicht angedockt.");
        Rules.Require(HasRequiredRoles, $"Besatzung von {Name} unvollständig, es fehlt: {string.Join(", ", MissingRoles())}");
        Rules.Require(Fuel == MaxFuel, $"Warpkern von {Name} ist nicht voll.");

        // Business Logic: the station releases the ship
        station.Undock(this);
    }

    // 2.7 HasEnoughFuelTo
    public bool HasEnoughFuelTo(Coordinate target)
    {
        ArgumentNullException.ThrowIfNull(target);

        int jumps = (int)Math.Ceiling(DistanceTo(target) / WarpRange);
        return Fuel >= jumps * FuelPerWarp;
    }

    // 2.7 CanWarpTo
    public bool CanWarpTo(Coordinate target)
    {
        ArgumentNullException.ThrowIfNull(target);
        return Status == ShipStatus.InSpace && HasRequiredRoles && HasEnoughFuelTo(target);
    }

    public bool CanWarpTo(SpaceStation station)
    {
        ArgumentNullException.ThrowIfNull(station);
        return CanWarpTo(station.Position);
    }

    // 2.8 WarpTo
    public void WarpTo(Coordinate target)
    {
        // Guard
        ArgumentNullException.ThrowIfNull(target);

        // Business Rule
        Rules.Require(CanWarpTo(target), $"{Name} kann nicht nach {target} springen.");

        // Business Logic: at most WarpRange on the line to the target
        double distance = DistanceTo(target);
        Coordinate next = distance <= WarpRange
            ? target
            : new Coordinate(
                (int)Math.Round(Position.X + (target.X - Position.X) * WarpRange / distance),
                (int)Math.Round(Position.Y + (target.Y - Position.Y) * WarpRange / distance));

        MoveTo(next);
        Fuel -= FuelPerWarp;

        // Audit Log
        Logbook.Add(LogType.Warp, $"Warp-Sprung nach {Position}, Antimaterie {Fuel}/{MaxFuel}");
    }

    public void WarpTo(SpaceStation station)
    {
        // Guard
        ArgumentNullException.ThrowIfNull(station);

        // Business Logic: jump, dock on arrival
        WarpTo(station.Position);
        if (Position == station.Position)
            station.Dock(this);
    }

    // 3.1 SendDistressSignal
    public void SendDistressSignal(string reason)
    {
        // Guard
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        // Business Rule: only in space, not docked, not twice
        Rules.Require(Status == ShipStatus.InSpace, $"{Name} kann jetzt keinen Notruf senden.");

        // Business Logic
        Distress = new DistressSignal(reason, DateTime.UtcNow);

        // Audit Log
        Logbook.Add(LogType.Distress, $"NOTRUF: {Distress.Reason}");
    }

    // 3.1 ClearDistressSignal
    public void ClearDistressSignal()
    {
        // Business Rule
        Rules.Require(Distress is not null, $"{Name} hat keinen Notruf.");

        // Business Logic
        Distress = null;

        // Audit Log
        Logbook.Add(LogType.Distress, "Notruf aufgehoben");
    }

    // 4.4 IsInSensorRange
    public bool IsInSensorRange(BaseShip other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return DistanceTo(other) <= SensorRange;
    }

    // 4.4 Scan
    public virtual IEnumerable<BaseShip> Scan(IEnumerable<BaseShip> ships)
    {
        ArgumentNullException.ThrowIfNull(ships);

        return ships
            .Where(s => s != this)
            .WithinRange(Position, SensorRange);
    }

    // --- Ausgabe ---

    // Eine Zeile für Meldungen: "Xhosa, Distress, bei (145,200) Lichtjahre"
    public override string ToString() => $"{Name}, {Status}, bei {Position}";

    // 1.15 Report
    public virtual string Report()
    {
        string crew = _crew.Count == 0 ? "-" : string.Join(", ", _crew);
        return $"""
            {Name} ({GetType().Name})
              {"Status",-12}{Status}
              {"Readiness",-12}{Readiness}
              {"Position",-12}{Position}
              {"Fuel",-12}{Fuel}/{MaxFuel}
              {"Crew",-12}{CrewCount}/{MaxCrew}: {crew}
            """;
    }
}

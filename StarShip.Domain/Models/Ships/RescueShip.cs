using StarShip.Domain.Enums;
using StarShip.Domain.Models.Shared;
using StarShip.Domain.Models.Stations;

namespace StarShip.Domain.Models.Ships;

public class RescueShip : BaseShip
{
    // --- Constants ---

    private static readonly IReadOnlyDictionary<CrewRole, int> Roles =
        new Dictionary<CrewRole, int> { [CrewRole.Captain] = 1, [CrewRole.Pilot] = 1, [CrewRole.Medic] = 1 };

    // --- Ctor ---

    public RescueShip(string name, Coordinate position) : base(name, position, Roles)
    {
    }

    // --- 4.2 CanRescue und Rescue ---

    public bool CanRescue(BaseShip target, SpaceStation home) =>
        RescueBlocker(target, home) is null;

    public void Rescue(BaseShip target, SpaceStation home)
    {
        // Guard + Business Rules (alle fünf, vor der ersten Änderung)
        string? blocker = RescueBlocker(target, home);
        Rules.Require(blocker is null, blocker ?? string.Empty);

        // Business Logic: remember the signal, then take over the crew
        var signal = target.Distress ?? throw new StarshipException($"{target.Name} hat keinen Notruf.");
        int count = target.CrewCount;

        foreach (var member in target.Crew.ToList())
        {
            target.Unboard(member);
            Board(member);
        }

        Logbook.Append(target.Logbook);
        target.ClearDistressSignal();

        // Audit Log
        Logbook.Add(LogType.Rescue,
            $"Crew von {target.Name} übernommen ({count} Personen), Notruf von {signal.SentAt:HH:mm:ss} beantwortet");
    }

    // --- 4.5 Scan ---

    public override IEnumerable<BaseShip> Scan(IEnumerable<BaseShip> ships) =>
        base.Scan(ships).Where(s => s.Status == ShipStatus.Distress);

    // --- Helpers ---

    /// <summary>Returns the first broken rescue rule as a message, or null.</summary>
    private string? RescueBlocker(BaseShip target, SpaceStation home)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(home);

        if (target.Status != ShipStatus.Distress)
            return $"{target.Name} hat keinen Notruf.";
        if (Position != target.Position)
            return $"{Name} ist nicht bei {target.Name}.";
        if (!HasRequiredRoles)
            return $"Besatzung von {Name} unvollständig.";
        if (CrewCount + target.CrewCount > MaxCrew)
            return $"{Name} hat nicht genug Platz.";
        if (!HasEnoughFuelTo(home.Position))
            return $"Antimaterie von {Name} reicht nicht bis {home.Name}.";

        return null;
    }
}

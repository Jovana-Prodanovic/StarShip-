using StarShip.Domain.Enums;
using StarShip.Domain.Models.Shared;

namespace StarShip.Domain.Models.Ships;

public class CargoShip : BaseShip
{
    // --- Constants ---

    private static readonly IReadOnlyDictionary<CrewRole, int> Roles =
        new Dictionary<CrewRole, int> { [CrewRole.Captain] = 1, [CrewRole.Pilot] = 1 };

    // --- Props ---

    public int MaxCargo { get; init; }       // Invariante: größer als 0
    public int Cargo { get; private set; }   // Invariante: 0 bis MaxCargo

    // --- 2.9 Queries ---

    public bool IsFull => Cargo == MaxCargo;
    public int CargoPercent => Cargo * 100 / MaxCargo;

    // --- Ctor ---

    public CargoShip(string name, Coordinate position, int maxCargo) : base(name, position, Roles)
    {
        // Guard: maxCargo must be positive
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxCargo);

        MaxCargo = maxCargo;
    }

    // --- Business Methods ---

    // 2.5 Load
    public void Load(int tons)
    {
        // Guard
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tons);

        // Business Rules
        Rules.Require(IsDocked, $"{Name} lädt nur im Dock.");
        Rules.Require(Cargo + tons <= MaxCargo, $"{Name} hat nur Platz für {MaxCargo - Cargo} t.");

        // Business Logic
        Cargo += tons;

        // Audit Log
        Logbook.Add(LogType.Cargo, $"{tons} t geladen, {Cargo}/{MaxCargo}");
    }

    // 2.5 Unload
    public void Unload(int tons)
    {
        // Guard
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tons);

        // Business Rules
        Rules.Require(IsDocked, $"{Name} entlädt nur im Dock.");
        Rules.Require(tons <= Cargo, $"{Name} hat nur {Cargo} t geladen.");

        // Business Logic
        Cargo -= tons;

        // Audit Log
        Logbook.Add(LogType.Cargo, $"{tons} t entladen, {Cargo}/{MaxCargo}");
    }

    // --- 2.11 Report ---

    public override string Report() =>
        base.Report() + Environment.NewLine +
        $"  {"Cargo",-12}{Cargo}/{MaxCargo} t ({CargoPercent} %)";
}

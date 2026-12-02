using StarShip.Domain.Enums;

namespace StarShip.Domain.Models.Queries;

// 1.9 RoleCount: "Captain: 2"
public record RoleCount(CrewRole Role, int Count)
{
    public override string ToString() => $"{Role}: {Count}";
}

// 2.10 FuelByType: "CargoShip: 18"
public record FuelByType(string Type, int Fuel)
{
    public override string ToString() => $"{Type}: {Fuel}";
}

// 4.6 LogTypeCount: "Crew: 9"
public record LogTypeCount(LogType Type, int Count)
{
    public override string ToString() => $"{Type}: {Count}";
}

// 5.1 YearCount: "2355: 1"
public record YearCount(int Year, int Count)
{
    public override string ToString() => $"{Year}: {Count}";
}

// 5.2 TypeCount: "CargoShip: 1"
public record TypeCount(string Type, int Count)
{
    public override string ToString() => $"{Type}: {Count}";
}

using StarShip.Domain.Enums;
using StarShip.Domain.Models.Shared;
using StarShip.Domain.Models.Ships;

namespace StarShip.Domain.Models.Queries;

public static class ShipQueries
{
    // --- 2.10 ---

    // LINQ: Where, ToList
    /// <summary>All ships that are in space without distress.</summary>
    public static IReadOnlyList<BaseShip> InSpace(this IEnumerable<BaseShip> ships) =>
        ships.Where(s => s.Status == ShipStatus.InSpace).ToList();

    public static bool AnyInSpace(this IEnumerable<BaseShip> ships) =>
        ships.Any(s => s.Status == ShipStatus.InSpace);

    public static bool AllDocked(this IEnumerable<BaseShip> ships) =>
        ships.All(s => s.Status == ShipStatus.Docked);

    public static IReadOnlyList<string> ReadyToLaunch(this IEnumerable<BaseShip> ships) =>
        ships.Where(s => s.Readiness == Readiness.Ready).Select(s => s.Name).ToList();

    public static int TotalCargo(this IEnumerable<BaseShip> ships) =>
        ships.OfType<CargoShip>().Sum(c => c.Cargo);

    public static IReadOnlyList<FuelByType> TotalFuelByType(this IEnumerable<BaseShip> ships) =>
        ships
            .GroupBy(s => s.GetType().Name)
            .Select(g => new FuelByType(g.Key, g.Sum(s => s.Fuel)))
            .ToList();

    // --- 3.2 ---

    public static bool AnyInDistress(this IEnumerable<BaseShip> ships) =>
        ships.Any(s => s.Status == ShipStatus.Distress);

    public static IReadOnlyList<BaseShip> InDistress(this IEnumerable<BaseShip> ships) =>
        ships.Where(s => s.Status == ShipStatus.Distress).ToList();

    public static BaseShip? Nearest(this IEnumerable<BaseShip> ships, Coordinate origin) =>
        ships.MinBy(s => s.DistanceTo(origin));

    public static BaseShip? Farthest(this IEnumerable<BaseShip> ships, Coordinate origin) =>
        ships.MaxBy(s => s.DistanceTo(origin));

    public static IReadOnlyList<DistressReport> DistressReports(this IEnumerable<BaseShip> ships) =>
        ships
            .Where(s => s.Distress is not null)
            .OrderBy(s => s.Distress!.SentAt)
            .Select(s => new DistressReport(s.Name, s.Distress!.Reason, s.Distress!.SentAt))
            .ToList();

    // --- 4.3 ---

    public static IReadOnlyList<BaseShip> WithinRange(this IEnumerable<BaseShip> ships, Coordinate origin, int range) =>
        ships
            .Where(s => s.DistanceTo(origin) <= range)
            .OrderBy(s => s.DistanceTo(origin))
            .ToList();

    // --- 5.1 ---

    public static BaseShip? Oldest(this IEnumerable<BaseShip> ships) =>
        ships.MinBy(s => s.BuiltAt);

    public static BaseShip? Newest(this IEnumerable<BaseShip> ships) =>
        ships.MaxBy(s => s.BuiltAt);

    public static BaseShip? WithLargestCrew(this IEnumerable<BaseShip> ships) =>
        ships.MaxBy(s => s.CrewCount);

    public static IReadOnlyList<YearCount> PerBuildYear(this IEnumerable<BaseShip> ships) =>
        ships
            .GroupBy(s => s.BuiltAt.Year)
            .Select(g => new YearCount(g.Key, g.Count()))
            .OrderBy(y => y.Year)
            .ToList();
}

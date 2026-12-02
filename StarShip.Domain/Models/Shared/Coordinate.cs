namespace StarShip.Domain.Models.Shared;

public record Coordinate(int X, int Y)
{
    // 2.1 DistanceTo (Pythagoras)
    public double DistanceTo(Coordinate other)
    {
        ArgumentNullException.ThrowIfNull(other);

        int dx = other.X - X;
        int dy = other.Y - Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    // 1.11 ToString
    public override string ToString() => $"({X},{Y}) Lichtjahre";
}

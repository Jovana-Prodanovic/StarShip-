using StarShip.Domain.Models.Shared;

namespace StarShip.Domain.Models.Entities;

public abstract class BaseEntity : IEquatable<BaseEntity>
{
    // --- Props ---

    public Guid Id { get; init; } = Guid.CreateVersion7();
    public DateOnly BuiltAt { get; init; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public Logbook Logbook { get; }
    public string Name { get; init; }
    public Coordinate Position { get; private set; }

    // --- Ctor ---

    protected BaseEntity(string name, Coordinate position)
    {
        // Guard: name must not be empty, position must not be null
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(position);

        Name = name.Trim();
        Position = position;
        Logbook = new Logbook(this);
    }

    // --- Business Methods ---

    protected void MoveTo(Coordinate target)
    {
        // Guard: target must not be null
        ArgumentNullException.ThrowIfNull(target);

        // Business Logic: change the position
        Position = target;
    }

    // --- 2.2 Queries ---

    public double DistanceTo(Coordinate target)
    {
        ArgumentNullException.ThrowIfNull(target);
        return Position.DistanceTo(target);
    }

    public double DistanceTo(BaseEntity other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Position.DistanceTo(other.Position);
    }

    // --- 1.12 ToString ---

    public override string ToString() => $"{Name} bei {Position}";

    // --- Equality ---

    public bool Equals(BaseEntity? other) =>
        other is not null &&
        other.GetType() == GetType() &&
        other.Id == Id;

    public override bool Equals(object? obj) =>
        Equals(obj as BaseEntity);

    public override int GetHashCode() =>
        Id.GetHashCode();

    // --- Equality Operators ---

    public static bool operator ==(BaseEntity? left, BaseEntity? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(BaseEntity? left, BaseEntity? right) =>
        !(left == right);
}

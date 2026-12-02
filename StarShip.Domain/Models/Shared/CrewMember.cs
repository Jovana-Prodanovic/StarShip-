using StarShip.Domain.Enums;

namespace StarShip.Domain.Models.Shared;

public record CrewMember
{
    // --- Props ---

    public string Name { get; init; }
    public CrewRole Role { get; init; }

    // --- Ctor ---

    public CrewMember(string name, CrewRole role)
    {
        // Guard: name must not be empty
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        Role = role;
    }

    // --- 1.4 Factory Methods ---

    public static CrewMember Captain(string name) => new(name, CrewRole.Captain);
    public static CrewMember Pilot(string name) => new(name, CrewRole.Pilot);
    public static CrewMember Engineer(string name) => new(name, CrewRole.Engineer);
    public static CrewMember Medic(string name) => new(name, CrewRole.Medic);

    // --- 1.13 ToString ---

    public override string ToString() => $"{Name} ({Role})";
}

using StarShip.Domain.Enums;
using StarShip.Domain.Models.Queries;
using StarShip.Domain.Models.Shared;

namespace StarShip.Domain.Models.Entities;

public class Logbook
{
    // --- Fields ---

    private readonly List<LogEntry> _entries = [];     // Invariante: nur anhängen, nie löschen oder ändern

    // --- Props ---

    public BaseEntity Owner { get; }

    // --- Queries ---

    public IReadOnlyList<LogEntry> Entries => _entries.AsReadOnly();
    public int Count => _entries.Count;
    public LogEntry? First => _entries.FirstOrDefault();
    public LogEntry? Last => _entries.LastOrDefault();

    // --- Ctor ---

    public Logbook(BaseEntity owner)
    {
        // Guard: owner must not be null
        ArgumentNullException.ThrowIfNull(owner);

        Owner = owner;
    }

    // --- Business Methods ---

    /// <summary>Adds an entry with the current time and the owner as actor.</summary>
    public void Add(LogType type, string message)
    {
        // Guard: message must not be empty
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        // Business Logic: append only, never remove
        _entries.Add(new LogEntry(DateTime.UtcNow, type, Owner.Name, message.Trim()));
    }

    // 4.1 Append
    public void Append(Logbook other)
    {
        // Guard
        ArgumentNullException.ThrowIfNull(other);

        // Business Rule: not the own logbook
        Rules.Require(!ReferenceEquals(other, this), "Ein Logbuch kann nicht an sich selbst angehängt werden.");

        // Business Logic: copy all entries in order (Actor stays the original author)
        _entries.AddRange(other._entries.ToList());
    }

    // --- 4.6 Queries ---

    public IReadOnlyList<LogEntry> ByType(LogType type) =>
        _entries.Where(e => e.Type == type).ToList();

    public LogEntry? LastOf(LogType type) =>
        _entries.Where(e => e.Type == type).LastOrDefault();

    public IReadOnlyList<LogTypeCount> CountByType() =>
        _entries
            .GroupBy(e => e.Type)
            .Select(g => new LogTypeCount(g.Key, g.Count()))
            .OrderByDescending(c => c.Count)
            .ToList();

    // --- 5.3 Format und Report ---

    public string Format(LogEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);

        string label = entry.Type == LogType.Distress ? "[!!]" : $"[{entry.Type}]";
        return $"{label,-10} {entry.Actor,-12} {entry.Message}";
    }

    public string Report() =>
        string.Join(Environment.NewLine, _entries.Select(Format));

    // --- 1.16 ToString ---

    public override string ToString() => $"Logbuch {Owner.Name}, {Count} Einträge";
}

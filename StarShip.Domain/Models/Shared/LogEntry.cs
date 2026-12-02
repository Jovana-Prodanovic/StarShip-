using StarShip.Domain.Enums;

namespace StarShip.Domain.Models.Shared;

// 0.3 LogEntry
public record LogEntry(DateTime At, LogType Type, string Actor, string Message);

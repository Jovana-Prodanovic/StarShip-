namespace StarShip.Domain.Models.Shared;

// 3.2 DistressReport
public record DistressReport(string Name, string Reason, DateTime SentAt)
{
    public override string ToString() => $"{Name}: {Reason} ({SentAt:HH:mm:ss})";
}

# StarShip – Eine Rettungsmission in fünf Akten

POS-Projekt (5BKIF Kolleg, HTL Spengergasse) in **C# / .NET 10**.
Deep Space 9, die Frachter Xhosa und Bok'Nor und das Rettungsschiff Rio Grande:
Andocken, Tanken, Crew zuteilen, Warp-Sprünge, Notruf und Rettung.

## Projektstruktur

| Projekt | Inhalt |
|---|---|
| `StarShip.Domain` | Klassenbibliothek mit dem Domänenmodell (Entities, Records, Enums, Queries) |
| `StarShip.App` | Konsolenanwendung, erzählt die Story in Akt 1 bis 5 (`Program.cs`) |
| `StarShip.Tests` | xUnit-Tests (Given / When / Then) |

**Domain:**
- `Models/Entities`: `BaseEntity`, `Logbook`
- `Models/Ships`: `BaseShip`, `CargoShip`, `RescueShip`
- `Models/Stations`: `SpaceStation`
- `Models/Shared`: `Coordinate`, `CrewMember`, `LogEntry`, `DistressSignal`, `DistressReport`
- `Models/Queries`: `ShipQueries` (Extension Methods mit LINQ) und Ergebnis-Records
- `Enums`: `CrewRole`, `ShipStatus`, `Readiness`, `LogType`
- `Models/Rules.cs`: `StarshipException` und `Rules.Require`

## Starten

```bash
dotnet build
dotnet run --project StarShip.App
dotnet test
```

## Verwendete Techniken

- Business Methods mit Guards und `Rules.Require`
- Beziehungen pflegen (Station ↔ Schiff), private Listen mit `IReadOnlyList`
- Records, Enums, Factory Methods
- `abstract`, `virtual` / `override` / `base`
- Pattern Matching und Switch Expressions (`Status`, `Readiness`, `Describe`)
- LINQ: `Where`, `Select`, `GroupBy`, `OrderBy`, `MinBy`, `MaxBy`, `Sum`, `All`, `Any`
- Extension Methods (`ShipQueries`)
- 44 Unit-Tests mit xUnit

## Autorin

Jovana Prodanović

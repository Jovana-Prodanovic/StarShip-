using StarShip.Domain.Models;
using StarShip.Domain.Models.Ships;

namespace StarShip.Tests;

public class CargoShipTests
{
    // --- 2.5 Load ---

    [Fact]
    public void Load_ShouldThrow_WhenCargoWouldExceedMaxCargo()
    {
        // Given
        var ds9 = TestData.Station();
        var bokNor = new CargoShip("Bok'Nor", TestData.Home, 60);
        ds9.Dock(bokNor);
        bokNor.Load(50);

        // When / Then
        Assert.Throws<StarshipException>(() => bokNor.Load(20));
        Assert.Equal(50, bokNor.Cargo);
    }
}

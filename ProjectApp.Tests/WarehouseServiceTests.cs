// ProjectApp.Test/WarehouseServiceTests.cs
using System;
using ProjectApp.ServiceAbstractions;
using Xunit;

public class WarehouseServiceTests : IClassFixture<InMemoryServicesFixture> {
    private readonly IWarehouseService _warehouseSvc;

    public WarehouseServiceTests(InMemoryServicesFixture fx) {
        _warehouseSvc = fx.WarehouseService;
    }

    [Fact]
    public void Create_ShouldAddNewWarehouse_WhenDataIsValid() {
        // Arrange
        var name = "Magazyn Testowy " + Guid.NewGuid();
        var address = "ul. Testowa 123, Warszawa";
        var capacity = 1000m;

        // Act
        var id = _warehouseSvc.Create(name, address, capacity);
        var created = _warehouseSvc.Get(id);

        // Assert
        Assert.NotEqual(Guid.Empty, id);
        Assert.NotNull(created);
        Assert.Equal(name, created!.Name);
        Assert.Equal(address, created.Address);
        Assert.Equal(capacity, created.TotalCapacity);
    }

    [Fact]
    public void Create_ShouldThrow_WhenNameIsEmpty() {
        // Arrange
        var address = "ul. Testowa 123, Warszawa";
        var capacity = 1000m;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _warehouseSvc.Create(" ", address, capacity));
    }

    [Fact]
    public void Create_ShouldThrow_WhenAddressIsEmpty() {
        // Arrange
        var name = "Magazyn Testowy " + Guid.NewGuid();
        var capacity = 1000m;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _warehouseSvc.Create(name, " ", capacity));
    }

    [Fact]
    public void Create_ShouldThrow_WhenCapacityIsZeroOrNegative() {
        // Arrange
        var name = "Magazyn Testowy " + Guid.NewGuid();
        var address = "ul. Testowa 123, Warszawa";

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _warehouseSvc.Create(name, address, 0));

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _warehouseSvc.Create(name, address, -100));
    }

    [Fact]
    public void Create_ShouldThrow_WhenDuplicateName() {
        // Arrange
        var name = "Magazyn Duplikat " + Guid.NewGuid();
        var address = "ul. Testowa 123, Warszawa";
        var capacity = 1000m;

        // Act
        var id = _warehouseSvc.Create(name, address, capacity);

        // Assert
        Assert.NotEqual(Guid.Empty, id);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            _warehouseSvc.Create(name, "ul. Inna 456, Kraków", 2000));
    }

    [Fact]
    public void Rename_ShouldChangeName_WhenValid() {
        // Arrange
        var originalName = "Magazyn DoZmiany " + Guid.NewGuid();
        var newName = "Nowa Nazwa Magazynu";
        var address = "ul. Testowa 123, Warszawa";
        var capacity = 1000m;

        var id = _warehouseSvc.Create(originalName, address, capacity);

        // Act
        var result = _warehouseSvc.Rename(id, newName);
        var warehouse = _warehouseSvc.Get(id);

        // Assert
        Assert.True(result);
        Assert.NotNull(warehouse);
        Assert.Equal(newName, warehouse!.Name);
    }

    [Fact]
    public void Rename_ShouldReturnFalse_WhenWarehouseDoesNotExist() {
        // Act
        var result = _warehouseSvc.Rename(Guid.NewGuid(), "Nowa Nazwa");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Rename_ShouldThrow_WhenDuplicateName() {
        // Arrange
        var name1 = "Magazyn A " + Guid.NewGuid();
        var name2 = "Magazyn B " + Guid.NewGuid();
        var address = "ul. Testowa 123, Warszawa";
        var capacity = 1000m;

        var id1 = _warehouseSvc.Create(name1, address, capacity);
        var id2 = _warehouseSvc.Create(name2, address, capacity);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            _warehouseSvc.Rename(id2, name1));
    }

    [Fact]
    public void UpdateAddress_ShouldChangeAddress_WhenValid() {
        // Arrange
        var name = "Magazyn Testowy " + Guid.NewGuid();
        var originalAddress = "ul. Stara 123, Warszawa";
        var newAddress = "ul. Nowa 456, Kraków";
        var capacity = 1000m;

        var id = _warehouseSvc.Create(name, originalAddress, capacity);

        // Act
        var result = _warehouseSvc.UpdateAddress(id, newAddress);
        var warehouse = _warehouseSvc.Get(id);

        // Assert
        Assert.True(result);
        Assert.NotNull(warehouse);
        Assert.Equal(newAddress, warehouse!.Address);
    }

    [Fact]
    public void UpdateCapacity_ShouldUpdateCapacity_WhenValid() {
        // Arrange
        var name = "Magazyn Testowy " + Guid.NewGuid();
        var address = "ul. Testowa 123, Warszawa";
        var originalCapacity = 1000m;
        var newTotalCapacity = 2000m;
        var newUsedCapacity = 500m;

        var id = _warehouseSvc.Create(name, address, originalCapacity);

        // Act
        var result = _warehouseSvc.UpdateCapacity(id, newTotalCapacity, newUsedCapacity);
        var warehouse = _warehouseSvc.Get(id);

        // Assert
        Assert.True(result);
        Assert.NotNull(warehouse);
        Assert.Equal(newTotalCapacity, warehouse!.TotalCapacity);
        Assert.Equal(newUsedCapacity, warehouse.UsedCapacity);
    }

    [Fact]
    public void UpdateCapacity_ShouldThrow_WhenUsedExceedsTotal() {
        // Arrange
        var name = "Magazyn Testowy " + Guid.NewGuid();
        var address = "ul. Testowa 123, Warszawa";
        var capacity = 1000m;

        var id = _warehouseSvc.Create(name, address, capacity);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _warehouseSvc.UpdateCapacity(id, 1000, 1500));
    }

    [Fact]
    public void Delete_ShouldDeactivateWarehouse() {
        // Arrange
        var name = "Magazyn DoUsunięcia " + Guid.NewGuid();
        var address = "ul. Testowa 123, Warszawa";
        var capacity = 1000m;

        var id = _warehouseSvc.Create(name, address, capacity);
        var existedBefore = _warehouseSvc.Get(id);

        // Assert (przed usunięciem)
        Assert.NotNull(existedBefore);
        Assert.True(existedBefore!.IsActive);

        // Act
        var result = _warehouseSvc.Delete(id);
        var after = _warehouseSvc.Get(id);

        // Assert
        Assert.True(result);
        Assert.NotNull(after);
        Assert.False(after!.IsActive);
    }

    [Fact]
    public void Delete_ShouldReturnFalse_WhenWarehouseDoesNotExist() {
        // Act
        var result = _warehouseSvc.Delete(Guid.NewGuid());

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Search_ShouldFindWarehousesByNameFragment() {
        // Arrange
        var name = "Magazyn Test Wyszukiwania " + Guid.NewGuid();
        var address = "ul. Testowa 123, Warszawa";
        var capacity = 1000m;

        var id = _warehouseSvc.Create(name, address, capacity);

        // Act
        var results = _warehouseSvc.Search("Wyszukiwania");

        // Assert
        Assert.Contains(results, w => w.Id == id);
    }

    [Fact]
    public void GetAll_ShouldReturnOnlyActiveWarehouses() {
        // Arrange
        var name1 = "Magazyn Aktywny " + Guid.NewGuid();
        var name2 = "Magazyn Nieaktywny " + Guid.NewGuid();
        var address = "ul. Testowa 123, Warszawa";
        var capacity = 1000m;

        var id1 = _warehouseSvc.Create(name1, address, capacity);
        var id2 = _warehouseSvc.Create(name2, address, capacity);

        _warehouseSvc.Delete(id2);

        // Act
        var allWarehouses = _warehouseSvc.GetAll();

        // Assert
        Assert.Contains(allWarehouses, w => w.Id == id1);
        Assert.DoesNotContain(allWarehouses, w => w.Id == id2);
    }
}
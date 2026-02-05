// ProjectApp.Test/EmployeeServiceTests.cs
using System;
using ProjectApp.ServiceAbstractions;
using Xunit;

public class EmployeeServiceTests : IClassFixture<InMemoryServicesFixture> {
    private readonly IEmployeeService _employeeSvc;
    private readonly IWarehouseService _warehouseSvc;

    public EmployeeServiceTests(InMemoryServicesFixture fx) {
        _employeeSvc = fx.EmployeeService;
        _warehouseSvc = fx.WarehouseService;
    }

    [Fact]
    public void CreateEmployee_ShouldAddNewEmployee_WhenDataIsValid() {
        // Arrange
        var login = "login_test_" + Guid.NewGuid();
        var passwordHash = "hashed_password";
        var email = "test" + Guid.NewGuid() + "@firma.pl";
        var firstName = "Jan";
        var lastName = "Kowalski";
        var hireDate = new DateTime(2020, 1, 15);
        var position = "Magazynier";

        // Act
        var id = _employeeSvc.CreateEmployee(login, passwordHash, email, firstName, lastName, hireDate, position, null);
        var created = _employeeSvc.Get(id);

        // Assert
        Assert.NotEqual(Guid.Empty, id);
        Assert.NotNull(created);
        Assert.Equal(login, created!.Login);
        Assert.Equal(email, created.Email);
        Assert.Equal(firstName, created.FirstName);
        Assert.Equal(lastName, created.LastName);
        Assert.Equal(hireDate, created.HireDate);
        Assert.Equal(position, created.Position);
    }

    [Fact]
    public void CreateEmployee_ShouldThrow_WhenLoginIsEmpty() {
        // Arrange
        var passwordHash = "hashed_password";
        var email = "test@firma.pl";
        var firstName = "Jan";
        var lastName = "Kowalski";
        var hireDate = new DateTime(2020, 1, 15);
        var position = "Magazynier";

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _employeeSvc.CreateEmployee(" ", passwordHash, email, firstName, lastName, hireDate, position, null));
    }

    [Fact]
    public void CreateEmployee_ShouldThrow_WhenHireDateIsInFuture() {
        // Arrange
        var login = "login_test_" + Guid.NewGuid();
        var passwordHash = "hashed_password";
        var email = "test@firma.pl";
        var firstName = "Jan";
        var lastName = "Kowalski";
        var hireDate = DateTime.Now.AddDays(1); // Data z przyszłości
        var position = "Magazynier";

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _employeeSvc.CreateEmployee(login, passwordHash, email, firstName, lastName, hireDate, position, null));
    }

    [Fact]
    public void CreateEmployee_ShouldAssignToWarehouse_WhenWarehouseIdIsValid() {
        // Arrange
        // Najpierw stworz magazyn
        var warehouseName = "Magazyn Testowy dla Pracownika " + Guid.NewGuid();
        var warehouseAddress = "ul. Testowa 123, Warszawa";
        var warehouseCapacity = 1000m;
        var warehouseId = _warehouseSvc.Create(warehouseName, warehouseAddress, warehouseCapacity);

        var login = "login_test_" + Guid.NewGuid();
        var passwordHash = "hashed_password";
        var email = "test" + Guid.NewGuid() + "@firma.pl";
        var firstName = "Jan";
        var lastName = "Kowalski";
        var hireDate = new DateTime(2020, 1, 15);
        var position = "Magazynier";

        // Act
        var id = _employeeSvc.CreateEmployee(login, passwordHash, email, firstName, lastName, hireDate, position, warehouseId);
        var employee = _employeeSvc.Get(id);

        // Assert
        Assert.NotNull(employee);
        Assert.NotNull(employee!.Warehouse);
        Assert.Equal(warehouseId, employee.Warehouse.Id);
    }

    [Fact]
    public void AssignToWarehouse_ShouldAssignEmployee_WhenValid() {
        // Arrange
        // Stwórz magazyn
        var warehouseName = "Magazyn Testowy " + Guid.NewGuid();
        var warehouseAddress = "ul. Testowa 123, Warszawa";
        var warehouseCapacity = 1000m;
        var warehouseId = _warehouseSvc.Create(warehouseName, warehouseAddress, warehouseCapacity);

        // Stwórz pracownika bez magazynu
        var login = "login_test_" + Guid.NewGuid();
        var passwordHash = "hashed_password";
        var email = "test" + Guid.NewGuid() + "@firma.pl";
        var firstName = "Jan";
        var lastName = "Kowalski";
        var hireDate = new DateTime(2020, 1, 15);
        var position = "Magazynier";
        var employeeId = _employeeSvc.CreateEmployee(login, passwordHash, email, firstName, lastName, hireDate, position, null);

        // Act
        // Przypisz do magazynu
        var result = _employeeSvc.AssignToWarehouse(employeeId, warehouseId);
        var employee = _employeeSvc.Get(employeeId);

        // Assert
        Assert.True(result);
        Assert.NotNull(employee!.Warehouse);
        Assert.Equal(warehouseId, employee.Warehouse.Id);
    }

    [Fact]
    public void RemoveFromWarehouse_ShouldRemoveAssignment_WhenValid() {
        // Arrange
        // Stwórz magazyn
        var warehouseName = "Magazyn Testowy " + Guid.NewGuid();
        var warehouseAddress = "ul. Testowa 123, Warszawa";
        var warehouseCapacity = 1000m;
        var warehouseId = _warehouseSvc.Create(warehouseName, warehouseAddress, warehouseCapacity);

        // Stwórz pracownika przypisanego do magazynu
        var login = "login_test_" + Guid.NewGuid();
        var passwordHash = "hashed_password";
        var email = "test" + Guid.NewGuid() + "@firma.pl";
        var firstName = "Jan";
        var lastName = "Kowalski";
        var hireDate = new DateTime(2020, 1, 15);
        var position = "Magazynier";
        var employeeId = _employeeSvc.CreateEmployee(login, passwordHash, email, firstName, lastName, hireDate, position, warehouseId);

        // Act
        // Usuń z magazynu
        var result = _employeeSvc.RemoveFromWarehouse(employeeId);
        var employee = _employeeSvc.Get(employeeId);

        // Assert
        Assert.True(result);
        Assert.Null(employee!.Warehouse);
    }

    [Fact]
    public void UpdatePosition_ShouldChangePosition_WhenValid() {
        // Arrange
        var login = "login_test_" + Guid.NewGuid();
        var passwordHash = "hashed_password";
        var email = "test" + Guid.NewGuid() + "@firma.pl";
        var firstName = "Jan";
        var lastName = "Kowalski";
        var hireDate = new DateTime(2020, 1, 15);
        var originalPosition = "Magazynier";
        var newPosition = "Kierownik zmiany";

        var id = _employeeSvc.CreateEmployee(login, passwordHash, email, firstName, lastName, hireDate, originalPosition, null);

        // Act
        var result = _employeeSvc.UpdatePosition(id, newPosition);
        var employee = _employeeSvc.Get(id);

        // Assert
        Assert.True(result);
        Assert.Equal(newPosition, employee!.Position);
    }

    [Fact]
    public void GetByWarehouse_ShouldReturnEmployees_WhenWarehouseHasEmployees() {
        // Arrange
        // Stwórz magazyn
        var warehouseName = "Magazyn Testowy " + Guid.NewGuid();
        var warehouseAddress = "ul. Testowa 123, Warszawa";
        var warehouseCapacity = 1000m;
        var warehouseId = _warehouseSvc.Create(warehouseName, warehouseAddress, warehouseCapacity);

        // Stwórz pracowników przypisanych do magazynu
        var employee1Id = _employeeSvc.CreateEmployee(
            "login1_" + Guid.NewGuid(), "hash1", "email1" + Guid.NewGuid() + "@firma.pl",
            "Jan", "Kowalski", new DateTime(2020, 1, 15), "Magazynier", warehouseId);

        var employee2Id = _employeeSvc.CreateEmployee(
            "login2_" + Guid.NewGuid(), "hash2", "email2" + Guid.NewGuid() + "@firma.pl",
            "Anna", "Nowak", new DateTime(2021, 3, 10), "Kierownik", warehouseId);

        // Stwórz pracownika bez magazynu
        var employee3Id = _employeeSvc.CreateEmployee(
            "login3_" + Guid.NewGuid(), "hash3", "email3" + Guid.NewGuid() + "@firma.pl",
            "Piotr", "Zieliński", new DateTime(2019, 5, 20), "Magazynier", null);

        // Act
        var employeesInWarehouse = _employeeSvc.GetByWarehouse(warehouseId);

        // Assert
        Assert.Contains(employeesInWarehouse, e => e.Id == employee1Id);
        Assert.Contains(employeesInWarehouse, e => e.Id == employee2Id);
        Assert.DoesNotContain(employeesInWarehouse, e => e.Id == employee3Id);
    }

    [Fact]
    public void Delete_ShouldDeactivateEmployee() {
        // Arrange
        var login = "login_test_" + Guid.NewGuid();
        var passwordHash = "hashed_password";
        var email = "test" + Guid.NewGuid() + "@firma.pl";
        var firstName = "Jan";
        var lastName = "Kowalski";
        var hireDate = new DateTime(2020, 1, 15);
        var position = "Magazynier";

        var id = _employeeSvc.CreateEmployee(login, passwordHash, email, firstName, lastName, hireDate, position, null);
        var existedBefore = _employeeSvc.Get(id);

        // Assert (przed usunięciem)
        Assert.NotNull(existedBefore);
        Assert.True(existedBefore!.IsActive);

        // Act
        var result = _employeeSvc.Delete(id);
        var after = _employeeSvc.Get(id);

        // Assert
        Assert.True(result);
        Assert.NotNull(after);
        Assert.False(after!.IsActive);
    }
}
// ProjectApp.Test/CustomerServiceTests.cs
using System;
using ProjectApp.ServiceAbstractions;
using Xunit;

public class CustomerServiceTests : IClassFixture<InMemoryServicesFixture> {
    private readonly ICustomerService _customerSvc;

    public CustomerServiceTests(InMemoryServicesFixture fx) {
        _customerSvc = fx.CustomerService;
    }

    [Fact]
    public void Create_ShouldAddNewCustomer_WhenDataIsValid() {
        // Arrange
        var companyName = "Firma Testowa " + Guid.NewGuid();
        var address = "ul. Testowa 123, Warszawa";
        var nip = "123456789" + Guid.NewGuid().ToString().Substring(0, 3);
        var email = "test@firma.pl";
        var phone = "+48 123 456 789";

        // Act
        var id = _customerSvc.Create(companyName, address, nip, email, phone);
        var created = _customerSvc.Get(id);

        // Assert
        Assert.NotEqual(Guid.Empty, id);
        Assert.NotNull(created);
        Assert.Equal(companyName, created!.CompanyName);
        Assert.Equal(address, created.Address);
        Assert.Equal(nip, created.NIP);
        Assert.Equal(email, created.Email);
        Assert.Equal(phone, created.Phone);
    }

    [Fact]
    public void Create_ShouldThrow_WhenCompanyNameIsEmpty() {
        // Arrange
        var address = "ul. Testowa 123, Warszawa";
        var nip = "123456789";
        var email = "test@firma.pl";
        var phone = "+48 123 456 789";

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _customerSvc.Create(" ", address, nip, email, phone));
    }

    [Fact]
    public void Create_ShouldThrow_WhenAddressIsEmpty() {
        // Arrange
        var companyName = "Firma Testowa " + Guid.NewGuid();
        var nip = "123456789";
        var email = "test@firma.pl";
        var phone = "+48 123 456 789";

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _customerSvc.Create(companyName, " ", nip, email, phone));
    }

    [Fact]
    public void Create_ShouldThrow_WhenNipIsEmpty() {
        // Arrange
        var companyName = "Firma Testowa " + Guid.NewGuid();
        var address = "ul. Testowa 123, Warszawa";
        var email = "test@firma.pl";
        var phone = "+48 123 456 789";

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _customerSvc.Create(companyName, address, " ", email, phone));
    }

    [Fact]
    public void Create_ShouldThrow_WhenDuplicateNip() {
        // Arrange
        var nip = "NIP-DUPLIKAT-" + Guid.NewGuid();
        var companyName1 = "Firma A " + Guid.NewGuid();
        var companyName2 = "Firma B " + Guid.NewGuid();
        var address = "ul. Testowa 123, Warszawa";
        var email = "test@firma.pl";
        var phone = "+48 123 456 789";

        // Act
        var id = _customerSvc.Create(companyName1, address, nip, email, phone);

        // Assert
        Assert.NotEqual(Guid.Empty, id);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            _customerSvc.Create(companyName2, address, nip, "inny@firma.pl", phone));
    }

    [Fact]
    public void UpdateCompanyName_ShouldChangeCompanyName_WhenValid() {
        // Arrange
        var originalName = "Firma DoZmiany " + Guid.NewGuid();
        var newName = "Nowa Nazwa Firmy";
        var address = "ul. Testowa 123, Warszawa";
        var nip = "123456789" + Guid.NewGuid().ToString().Substring(0, 3);
        var email = "test@firma.pl";
        var phone = "+48 123 456 789";

        var id = _customerSvc.Create(originalName, address, nip, email, phone);

        // Act
        var result = _customerSvc.UpdateCompanyName(id, newName);
        var customer = _customerSvc.Get(id);

        // Assert
        Assert.True(result);
        Assert.NotNull(customer);
        Assert.Equal(newName, customer!.CompanyName);
    }

    [Fact]
    public void UpdateAddress_ShouldChangeAddress_WhenValid() {
        // Arrange
        var companyName = "Firma Testowa " + Guid.NewGuid();
        var originalAddress = "ul. Stara 123, Warszawa";
        var newAddress = "ul. Nowa 456, Kraków";
        var nip = "123456789" + Guid.NewGuid().ToString().Substring(0, 3);
        var email = "test@firma.pl";
        var phone = "+48 123 456 789";

        var id = _customerSvc.Create(companyName, originalAddress, nip, email, phone);

        // Act
        var result = _customerSvc.UpdateAddress(id, newAddress);
        var customer = _customerSvc.Get(id);

        // Assert
        Assert.True(result);
        Assert.NotNull(customer);
        Assert.Equal(newAddress, customer!.Address);
    }

    [Fact]
    public void Delete_ShouldDeactivateCustomer() {
        // Arrange
        var companyName = "Firma DoUsunięcia " + Guid.NewGuid();
        var address = "ul. Testowa 123, Warszawa";
        var nip = "123456789" + Guid.NewGuid().ToString().Substring(0, 3);
        var email = "test@firma.pl";
        var phone = "+48 123 456 789";

        var id = _customerSvc.Create(companyName, address, nip, email, phone);
        var existedBefore = _customerSvc.Get(id);

        // Assert (przed usunięciem)
        Assert.NotNull(existedBefore);
        Assert.True(existedBefore!.IsActive);

        // Act
        var result = _customerSvc.Delete(id);
        var after = _customerSvc.Get(id);

        // Assert
        Assert.True(result);
        Assert.NotNull(after);
        Assert.False(after!.IsActive);
    }

    [Fact]
    public void Search_ShouldFindCustomersByCompanyNameFragment() {
        // Arrange
        var companyName = "Firma Test Wyszukiwania " + Guid.NewGuid();
        var address = "ul. Testowa 123, Warszawa";
        var nip = "123456789" + Guid.NewGuid().ToString().Substring(0, 3);
        var email = "test@firma.pl";
        var phone = "+48 123 456 789";

        var id = _customerSvc.Create(companyName, address, nip, email, phone);

        // Act
        var results = _customerSvc.Search("Wyszukiwania");

        // Assert
        Assert.Contains(results, c => c.Id == id);
    }

    [Fact]
    public void GetAll_ShouldReturnOnlyActiveCustomers() {
        // Arrange
        var companyName1 = "Firma Aktywna " + Guid.NewGuid();
        var companyName2 = "Firma Nieaktywna " + Guid.NewGuid();
        var address = "ul. Testowa 123, Warszawa";
        var nip1 = "NIP-1-" + Guid.NewGuid();
        var nip2 = "NIP-2-" + Guid.NewGuid();
        var email = "test@firma.pl";
        var phone = "+48 123 456 789";

        var id1 = _customerSvc.Create(companyName1, address, nip1, email, phone);
        var id2 = _customerSvc.Create(companyName2, address, nip2, email, phone);

        _customerSvc.Delete(id2);

        // Act
        var allCustomers = _customerSvc.GetAll();

        // Assert
        Assert.Contains(allCustomers, c => c.Id == id1);
        Assert.DoesNotContain(allCustomers, c => c.Id == id2);
    }
}
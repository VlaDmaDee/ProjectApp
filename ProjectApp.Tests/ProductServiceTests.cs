// ProjectApp.Test/ProductServiceTests.cs
using System;
using ProjectApp.ServiceAbstractions;
using Xunit;

public class ProductServiceTests : IClassFixture<InMemoryServicesFixture> {
    private readonly IProductService _productSvc;

    public ProductServiceTests(InMemoryServicesFixture fx) {
        _productSvc = fx.ProductService;
    }

    [Fact]
    public void Create_ShouldAddNewProduct_WhenDataIsValid() {
        // Arrange
        var name = "Produkt Testowy " + Guid.NewGuid();
        var sku = "SKU-TEST-" + Guid.NewGuid();
        var weight = 1.5m;
        var dimensions = "10x20x30 cm";

        // Act
        var id = _productSvc.Create(name, sku, weight, dimensions);
        var created = _productSvc.Get(id);

        // Assert
        Assert.NotEqual(Guid.Empty, id);
        Assert.NotNull(created);
        Assert.Equal(name, created!.Name);
        Assert.Equal(sku, created.SKU);
        Assert.Equal(weight, created.Weight);
        Assert.Equal(dimensions, created.Dimensions);
    }

    [Fact]
    public void Create_ShouldThrow_WhenNameIsEmpty() {
        // Arrange
        var sku = "SKU-TEST-" + Guid.NewGuid();
        var weight = 1.5m;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _productSvc.Create(" ", sku, weight, ""));
    }

    [Fact]
    public void Create_ShouldThrow_WhenSkuIsEmpty() {
        // Arrange
        var name = "Produkt Testowy " + Guid.NewGuid();
        var weight = 1.5m;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _productSvc.Create(name, " ", weight, ""));
    }

    [Fact]
    public void Create_ShouldThrow_WhenWeightIsZeroOrNegative() {
        // Arrange
        var name = "Produkt Testowy " + Guid.NewGuid();
        var sku = "SKU-TEST-" + Guid.NewGuid();

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _productSvc.Create(name, sku, 0, ""));

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _productSvc.Create(name, sku, -1.5m, ""));
    }

    [Fact]
    public void Create_ShouldThrow_WhenDuplicateName() {
        // Arrange
        var name = "Produkt Duplikat " + Guid.NewGuid();
        var sku1 = "SKU-TEST-1-" + Guid.NewGuid();
        var sku2 = "SKU-TEST-2-" + Guid.NewGuid();
        var weight = 1.5m;

        // Act
        var id = _productSvc.Create(name, sku1, weight, "");

        // Assert
        Assert.NotEqual(Guid.Empty, id);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            _productSvc.Create(name, sku2, 2.0m, ""));
    }

    [Fact]
    public void Create_ShouldThrow_WhenDuplicateSku() {
        // Arrange
        var name1 = "Produkt A " + Guid.NewGuid();
        var name2 = "Produkt B " + Guid.NewGuid();
        var sku = "SKU-DUPLIKAT-" + Guid.NewGuid();
        var weight = 1.5m;

        // Act
        var id = _productSvc.Create(name1, sku, weight, "");

        // Assert
        Assert.NotEqual(Guid.Empty, id);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            _productSvc.Create(name2, sku, 2.0m, ""));
    }

    [Fact]
    public void Rename_ShouldChangeName_WhenValid() {
        // Arrange
        var originalName = "Produkt DoZmiany " + Guid.NewGuid();
        var newName = "Nowa Nazwa Produktu";
        var sku = "SKU-TEST-" + Guid.NewGuid();
        var weight = 1.5m;

        var id = _productSvc.Create(originalName, sku, weight, "");

        // Act
        var result = _productSvc.Rename(id, newName);
        var product = _productSvc.Get(id);

        // Assert
        Assert.True(result);
        Assert.NotNull(product);
        Assert.Equal(newName, product!.Name);
    }

    [Fact]
    public void UpdateSku_ShouldChangeSku_WhenValid() {
        // Arrange
        var name = "Produkt Testowy " + Guid.NewGuid();
        var originalSku = "SKU-OLD-" + Guid.NewGuid();
        var newSku = "SKU-NEW-" + Guid.NewGuid();
        var weight = 1.5m;

        var id = _productSvc.Create(name, originalSku, weight, "");

        // Act
        var result = _productSvc.UpdateSku(id, newSku);
        var product = _productSvc.Get(id);

        // Assert
        Assert.True(result);
        Assert.NotNull(product);
        Assert.Equal(newSku, product!.SKU);
    }

    [Fact]
    public void UpdateSku_ShouldThrow_WhenDuplicateSku() {
        // Arrange
        var name1 = "Produkt A " + Guid.NewGuid();
        var name2 = "Produkt B " + Guid.NewGuid();
        var sku1 = "SKU-1-" + Guid.NewGuid();
        var sku2 = "SKU-2-" + Guid.NewGuid();
        var weight = 1.5m;

        var id1 = _productSvc.Create(name1, sku1, weight, "");
        var id2 = _productSvc.Create(name2, sku2, weight, "");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            _productSvc.UpdateSku(id2, sku1));
    }

    [Fact]
    public void Delete_ShouldDeactivateProduct() {
        // Arrange
        var name = "Produkt DoUsunięcia " + Guid.NewGuid();
        var sku = "SKU-TEST-" + Guid.NewGuid();
        var weight = 1.5m;

        var id = _productSvc.Create(name, sku, weight, "");
        var existedBefore = _productSvc.Get(id);

        // Assert (przed usunięciem)
        Assert.NotNull(existedBefore);
        Assert.True(existedBefore!.IsActive);

        // Act
        var result = _productSvc.Delete(id);
        var after = _productSvc.Get(id);

        // Assert
        Assert.True(result);
        Assert.NotNull(after);
        Assert.False(after!.IsActive);
    }

    [Fact]
    public void Search_ShouldFindProductsByNameFragment() {
        // Arrange
        var name = "Produkt Test Wyszukiwania " + Guid.NewGuid();
        var sku = "SKU-TEST-" + Guid.NewGuid();
        var weight = 1.5m;

        var id = _productSvc.Create(name, sku, weight, "");

        // Act
        var results = _productSvc.Search("Wyszukiwania");

        // Assert
        Assert.Contains(results, p => p.Id == id);
    }

    [Fact]
    public void GetAll_ShouldReturnOnlyActiveProducts() {
        // Arrange
        var name1 = "Produkt Aktywny " + Guid.NewGuid();
        var name2 = "Produkt Nieaktywny " + Guid.NewGuid();
        var sku1 = "SKU-1-" + Guid.NewGuid();
        var sku2 = "SKU-2-" + Guid.NewGuid();
        var weight = 1.5m;

        var id1 = _productSvc.Create(name1, sku1, weight, "");
        var id2 = _productSvc.Create(name2, sku2, weight, "");

        _productSvc.Delete(id2);

        // Act
        var allProducts = _productSvc.GetAll();

        // Assert
        Assert.Contains(allProducts, p => p.Id == id1);
        Assert.DoesNotContain(allProducts, p => p.Id == id2);
    }
}
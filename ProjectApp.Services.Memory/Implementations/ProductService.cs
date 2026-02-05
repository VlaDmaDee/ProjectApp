// ProjectApp.Services.Memory/ProductService.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;

namespace ProjectApp.Services {
    public class ProductService : IProductService {
        private readonly IProductRepository _products;
        private readonly IUnitOfWork _uow;

        public ProductService(IProductRepository products, IUnitOfWork uow) {
            _products = products;
            _uow = uow;
        }

        public Guid Create(string name, string sku, decimal weight, string dimensions) {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Nazwa produktu jest wymagana.", nameof(name));

            if (string.IsNullOrWhiteSpace(sku))
                throw new ArgumentException("SKU jest wymagane.", nameof(sku));

            if (weight <= 0)
                throw new ArgumentException("Waga musi byæ wiêksza od zera.", nameof(weight));

            // Sprawdzenie duplikatu nazwy
            if (_products.Query().Any(p => p.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase) && p.IsActive))
                throw new InvalidOperationException("Produkt o takiej nazwie ju¿ istnieje.");

            // Sprawdzenie duplikatu SKU
            if (_products.Query().Any(p => p.SKU.Equals(sku.Trim(), StringComparison.OrdinalIgnoreCase) && p.IsActive))
                throw new InvalidOperationException("Produkt z takim SKU ju¿ istnieje.");

            var product = new Product {
                Name = name.Trim(),
                SKU = sku.Trim(),
                Weight = weight,
                Dimensions = dimensions?.Trim() ?? "",
                IsActive = true
            };

            _products.Add(product);
            _uow.SaveChanges();
            return product.Id;
        }

        public Product? Get(Guid id) => _products.Get(id);

        public IReadOnlyList<Product> GetAll() => _products.Query()
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToList();

        public IReadOnlyList<Product> Search(string? nameFragment) {
            var q = _products.Query().Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(nameFragment)) {
                q = q.Where(p => p.Name.Contains(nameFragment, StringComparison.OrdinalIgnoreCase));
            }

            return q.OrderBy(p => p.Name).ToList();
        }

        public bool Rename(Guid id, string newName) {
            if (string.IsNullOrWhiteSpace(newName))
                return false;

            var product = _products.Get(id);
            if (product is null || !product.IsActive)
                return false;

            var trimmed = newName.Trim();

            // Sprawdzenie duplikatu
            if (_products.Query().Any(p => p.Id != id &&
                p.Name.Equals(trimmed, StringComparison.OrdinalIgnoreCase) &&
                p.IsActive))
                throw new InvalidOperationException("Inny aktywny produkt ma ju¿ tak¹ nazwê.");

            product.Name = trimmed;
            _uow.SaveChanges();
            return true;
        }

        public bool UpdateSku(Guid id, string newSku) {
            if (string.IsNullOrWhiteSpace(newSku))
                return false;

            var product = _products.Get(id);
            if (product is null || !product.IsActive)
                return false;

            var trimmed = newSku.Trim();

            // Sprawdzenie duplikatu SKU
            if (_products.Query().Any(p => p.Id != id &&
                p.SKU.Equals(trimmed, StringComparison.OrdinalIgnoreCase) &&
                p.IsActive))
                throw new InvalidOperationException("Inny aktywny produkt ma ju¿ takie SKU.");

            product.SKU = trimmed;
            _uow.SaveChanges();
            return true;
        }

        public bool Delete(Guid id) {
            var product = _products.Get(id);
            if (product is null)
                return false;

            // Zamiast fizycznego usuniêcia, deaktywujemy
            product.IsActive = false;
            _uow.SaveChanges();
            return true;
        }

        public bool Update(Guid id, string name, string sku, decimal weight, string dimensions) {
            var product = _products.Get(id);
            if (product is null || !product.IsActive) return false;

            // Walidacja
            if (weight <= 0) throw new ArgumentException("Waga musi byæ dodatnia");

            // Sprawdzenie duplikatów (tylko jeœli zmieniono nazwê/SKU)
            if (product.Name != name && _products.Query().Any(p => p.Name == name && p.IsActive))
                throw new InvalidOperationException("Nazwa zajêta.");

            // Aktualizacja pól
            product.Name = name;
            product.SKU = sku;
            product.Weight = weight;
            product.Dimensions = dimensions;

            _uow.SaveChanges();
            return true;
        }
    }
}
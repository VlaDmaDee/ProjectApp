// ProjectApp.Services.Memory/StockLevelService.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;

namespace ProjectApp.Services {
    public class StockLevelService : IStockLevelService {
        private readonly IStockLevelRepository _stockLevels;
        private readonly IWarehouseRepository _warehouses;
        private readonly IProductRepository _products;
        private readonly IUnitOfWork _uow;

        public StockLevelService(IStockLevelRepository stockLevels, IWarehouseRepository warehouses,
                               IProductRepository products, IUnitOfWork uow) {
            _stockLevels = stockLevels;
            _warehouses = warehouses;
            _products = products;
            _uow = uow;
        }

        public Guid CreateStockLevel(Guid warehouseId, Guid productId, string location, int minStockLevel) {
            var warehouse = _warehouses.Get(warehouseId);
            if (warehouse is null || !warehouse.IsActive)
                throw new ArgumentException("Magazyn nie istnieje lub nie jest aktywny.");

            var product = _products.Get(productId);
            if (product is null || !product.IsActive)
                throw new ArgumentException("Produkt nie istnieje lub nie jest aktywny.");

            if (minStockLevel < 0)
                throw new ArgumentException("Minimalny stan nie mo¿e byæ ujemny.", nameof(minStockLevel));

            // Sprawdzenie czy ju¿ istnieje rekord dla tej kombinacji magazyn-produkt
            if (_stockLevels.Query().Any(sl =>
                sl.Warehouse.Id == warehouseId &&
                sl.Product.Id == productId))
                throw new InvalidOperationException("Stan magazynowy dla tej kombinacji ju¿ istnieje.");

            var stockLevel = new StockLevel {
                Warehouse = warehouse,
                Product = product,
                Location = location?.Trim() ?? "",
                MinStockLevel = minStockLevel,
                QuantityOnHand = 0,
                ReservedQuantity = 0
            };

            _stockLevels.Add(stockLevel);
            _uow.SaveChanges();
            return stockLevel.Id;
        }

        public StockLevel? Get(Guid id) => _stockLevels.Get(id);

        public IReadOnlyList<StockLevel> GetAll() => _stockLevels.Query()
            .OrderBy(sl => sl.Warehouse.Name)
            .ThenBy(sl => sl.Product.Name)
            .ToList();

        public IReadOnlyList<StockLevel> GetByWarehouse(Guid warehouseId) => _stockLevels.Query()
            .Where(sl => sl.Warehouse.Id == warehouseId)
            .OrderBy(sl => sl.Product.Name)
            .ToList();

        public IReadOnlyList<StockLevel> GetByProduct(Guid productId) => _stockLevels.Query()
            .Where(sl => sl.Product.Id == productId)
            .OrderBy(sl => sl.Warehouse.Name)
            .ToList();

        public bool UpdateQuantity(Guid stockLevelId, int quantityOnHand) {
            if (quantityOnHand < 0)
                throw new ArgumentException("Iloœæ na stanie nie mo¿e byæ ujemna.", nameof(quantityOnHand));

            var stockLevel = _stockLevels.Get(stockLevelId);
            if (stockLevel is null)
                return false;

            stockLevel.QuantityOnHand = quantityOnHand;
            _uow.SaveChanges();
            return true;
        }

        public bool UpdateReservedQuantity(Guid stockLevelId, int reservedQuantity) {
            if (reservedQuantity < 0)
                throw new ArgumentException("Zarezerwowana iloœæ nie mo¿e byæ ujemna.", nameof(reservedQuantity));

            var stockLevel = _stockLevels.Get(stockLevelId);
            if (stockLevel is null)
                return false;

            if (reservedQuantity > stockLevel.QuantityOnHand)
                throw new InvalidOperationException("Zarezerwowana iloœæ nie mo¿e przekraczaæ dostêpnej.");

            stockLevel.ReservedQuantity = reservedQuantity;
            _uow.SaveChanges();
            return true;
        }

        public bool UpdateLocation(Guid stockLevelId, string newLocation) {
            if (string.IsNullOrWhiteSpace(newLocation))
                return false;

            var stockLevel = _stockLevels.Get(stockLevelId);
            if (stockLevel is null)
                return false;

            stockLevel.Location = newLocation.Trim();
            _uow.SaveChanges();
            return true;
        }

        public bool Delete(Guid id) {
            var stockLevel = _stockLevels.Get(id);
            if (stockLevel is null)
                return false;

            // Sprawdzenie czy stan nie jest u¿ywany w zamówieniach
            // (mo¿na dodaæ logikê sprawdzaj¹c¹ czy QuantityOnHand > 0 lub ReservedQuantity > 0)

            _stockLevels.Remove(stockLevel);
            _uow.SaveChanges();
            return true;
        }

        public void DecreaseStock(Guid productId, int quantity) {
            // 1. Szukamy magazynu, który ma wystarczaj¹c¹ iloœæ DOSTÊPN¥ (AvailableQuantity)
            // AvailableQuantity to (QuantityOnHand - ReservedQuantity)
            var stockEntry = _stockLevels.Query()
                .FirstOrDefault(s => s.Product.Id == productId && s.AvailableQuantity >= quantity);

            if (stockEntry == null) {
                var product = _products.Get(productId);
                string prodName = product?.Name ?? "Nieznany produkt";

                // Obliczamy ile jest ³¹cznie dostêpnych we wszystkich magazynach (dla informacji w b³êdzie)
                var totalAvailable = _stockLevels.Query()
                    .Where(s => s.Product.Id == productId)
                    .Sum(s => s.AvailableQuantity);

                throw new InvalidOperationException($"Brak wystarczaj¹cego towaru: {prodName}. Chcesz: {quantity}, Dostêpne: {totalAvailable}.");
            }

            // 2. Zamiast usuwaæ fizycznie, REZERWUJEMY towar
            // To automatycznie zmniejszy AvailableQuantity (bo Available = Hand - Reserved)
            stockEntry.ReservedQuantity += quantity;

            // 3. Zapis
            _uow.SaveChanges();
        }

        // Metoda do dodawania przyjêæ magazynowych (np. z dostawy)
        public void AddStock(Guid warehouseId, Guid productId, int quantity, string location) {
            var stock = _stockLevels.Query()
                .FirstOrDefault(s => s.Warehouse.Id == warehouseId && s.Product.Id == productId);

            if (stock != null) {
                stock.QuantityOnHand += quantity; // Zwiêkszamy fizyczny stan
            } else {
                var wh = _warehouses.Get(warehouseId);
                var prod = _products.Get(productId);
                if (wh == null || prod == null) return;

                var newStock = new StockLevel {
                    Warehouse = wh,
                    Product = prod,
                    QuantityOnHand = quantity,
                    ReservedQuantity = 0,
                    Location = location,    
                    MinStockLevel = 0
                };
                _stockLevels.Add(newStock);
            }
            _uow.SaveChanges();
        }
    }
}
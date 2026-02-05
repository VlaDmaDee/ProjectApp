// ProjectApp.Services.Memory/WarehouseService.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;

namespace ProjectApp.Services {
    public class WarehouseService : IWarehouseService {
        private readonly IWarehouseRepository _warehouses;
        private readonly IUnitOfWork _uow;

        public WarehouseService(IWarehouseRepository warehouses, IUnitOfWork uow) {
            _warehouses = warehouses;
            _uow = uow;
        }

        public Guid Create(string name, string address, decimal totalCapacity) {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Nazwa magazynu jest wymagana.", nameof(name));

            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Adres magazynu jest wymagany.", nameof(address));

            if (totalCapacity <= 0)
                throw new ArgumentException("Pojemnoœæ musi byæ wiêksza od zera.", nameof(totalCapacity));

            // Sprawdzenie duplikatu nazwy
            if (_warehouses.Query().Any(w => w.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Magazyn o takiej nazwie ju¿ istnieje.");

            var warehouse = new Warehouse {
                Name = name.Trim(),
                Address = address.Trim(),
                TotalCapacity = totalCapacity,
                UsedCapacity = 0,
                IsActive = true
            };

            _warehouses.Add(warehouse);
            _uow.SaveChanges();
            return warehouse.Id;
        }

        public Warehouse? Get(Guid id) => _warehouses.Get(id);

        public IReadOnlyList<Warehouse> GetAll() => _warehouses.Query()
            .Where(w => w.IsActive)
            .OrderBy(w => w.Name)
            .ToList();

        public IReadOnlyList<Warehouse> Search(string? nameFragment) {
            var q = _warehouses.Query().Where(w => w.IsActive);

            if (!string.IsNullOrWhiteSpace(nameFragment)) {
                q = q.Where(w => w.Name.Contains(nameFragment, StringComparison.OrdinalIgnoreCase));
            }

            return q.OrderBy(w => w.Name).ToList();
        }

        public bool Rename(Guid id, string newName) {
            if (string.IsNullOrWhiteSpace(newName))
                return false;

            var warehouse = _warehouses.Get(id);
            if (warehouse is null || !warehouse.IsActive)
                return false;

            var trimmed = newName.Trim();

            // Sprawdzenie duplikatu
            if (_warehouses.Query().Any(w => w.Id != id &&
                w.Name.Equals(trimmed, StringComparison.OrdinalIgnoreCase) &&
                w.IsActive))
                throw new InvalidOperationException("Inny aktywny magazyn ma ju¿ tak¹ nazwê.");

            warehouse.Name = trimmed;
            _uow.SaveChanges();
            return true;
        }

        public bool UpdateAddress(Guid id, string newAddress) {
            if (string.IsNullOrWhiteSpace(newAddress))
                return false;

            var warehouse = _warehouses.Get(id);
            if (warehouse is null || !warehouse.IsActive)
                return false;

            warehouse.Address = newAddress.Trim();
            _uow.SaveChanges();
            return true;
        }

        public bool UpdateCapacity(Guid id, decimal totalCapacity, decimal usedCapacity) {
            if (totalCapacity <= 0)
                throw new ArgumentException("Pojemnoœæ musi byæ wiêksza od zera.", nameof(totalCapacity));

            if (usedCapacity < 0 || usedCapacity > totalCapacity)
                throw new ArgumentException("U¿ywana pojemnoœæ musi byæ miêdzy 0 a ca³kowit¹ pojemnoœci¹.", nameof(usedCapacity));

            var warehouse = _warehouses.Get(id);
            if (warehouse is null || !warehouse.IsActive)
                return false;

            warehouse.TotalCapacity = totalCapacity;
            warehouse.UsedCapacity = usedCapacity;
            _uow.SaveChanges();
            return true;
        }

        public bool Delete(Guid id) {
            var warehouse = _warehouses.Get(id);
            if (warehouse is null)
                return false;

            // Zamiast fizycznego usuniecia, deaktywujemy
            warehouse.IsActive = false;
            _uow.SaveChanges();
            return true;
        }
    }
}
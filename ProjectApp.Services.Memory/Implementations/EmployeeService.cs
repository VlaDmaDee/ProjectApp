// ProjectApp.Services.Memory/EmployeeService.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;
using ProjectApp.DataModel.Enums;
using ProjectApp.ServiceAbstractions;

namespace ProjectApp.Services {
    public class EmployeeService : IEmployeeService {
        private readonly IEmployeeRepository _employees;
        private readonly IUserRepository _users;
        private readonly IWarehouseRepository _warehouses;
        private readonly IUnitOfWork _uow;

        public EmployeeService(IEmployeeRepository employees, IUserRepository users,
                             IWarehouseRepository warehouses, IUnitOfWork uow) {
            _employees = employees;
            _users = users;
            _warehouses = warehouses;
            _uow = uow;
        }

        public Guid CreateEmployee(string login, string passwordHash, string email, string firstName,
                                 string lastName, DateTime hireDate, string position, Guid? warehouseId) {
            if (string.IsNullOrWhiteSpace(login))
                throw new ArgumentException("Login jest wymagany.", nameof(login));

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Hash hasła jest wymagany.", nameof(passwordHash));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email jest wymagany.", nameof(email));

            if (string.IsNullOrWhiteSpace(position))
                throw new ArgumentException("Stanowisko jest wymagane.", nameof(position));

            // Sprawdzenie czy data zatrudnienia nie jest z przyszłości
            if (hireDate > DateTime.Now)
                throw new ArgumentException("Data zatrudnienia nie może być z przyszłości.", nameof(hireDate));

            Warehouse? warehouse = null;
            if (warehouseId.HasValue) {
                warehouse = _warehouses.Get(warehouseId.Value);
                if (warehouse is null || !warehouse.IsActive)
                    throw new ArgumentException("Magazyn nie istnieje lub nie jest aktywny.");
            }

            // Sprawdzenie duplikatu loginu
            if (_users.Query().Any(u => u.Login.Equals(login.Trim(), StringComparison.OrdinalIgnoreCase) && u.IsActive))
                throw new InvalidOperationException("Użytkownik o takim loginie już istnieje.");

            // Sprawdzenie duplikatu email
            if (_users.Query().Any(u => u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase) && u.IsActive))
                throw new InvalidOperationException("Użytkownik z takim emailem już istnieje.");

            var employee = new Employee {
                Login = login.Trim(),
                PasswordHash = passwordHash,
                Email = email.Trim(),
                FirstName = firstName?.Trim() ?? "",
                LastName = lastName?.Trim() ?? "",
                Role = RoleEnum.Employee,
                IsActive = true,
                HireDate = hireDate,
                Position = position.Trim(),
                Warehouse = warehouse
            };

            _employees.Add(employee);
            _users.Add(employee);
            _uow.SaveChanges();
            return employee.Id;
        }

        public Employee? Get(Guid id) => _employees.Get(id);

        public IReadOnlyList<Employee> GetAll() => _employees.Query()
            .Where(e => e.IsActive)
            .OrderBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .ToList();

        public IReadOnlyList<Employee> GetByWarehouse(Guid warehouseId) => _employees.Query()
            .Where(e => e.IsActive && e.Warehouse != null && e.Warehouse.Id == warehouseId)
            .OrderBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .ToList();

        public bool UpdatePosition(Guid id, string newPosition) {
            if (string.IsNullOrWhiteSpace(newPosition))
                return false;

            var employee = _employees.Get(id);
            if (employee is null || !employee.IsActive)
                return false;

            employee.Position = newPosition.Trim();
            _uow.SaveChanges();
            return true;
        }

        public bool AssignToWarehouse(Guid employeeId, Guid warehouseId) {
            var employee = _employees.Get(employeeId);
            if (employee is null || !employee.IsActive)
                return false;

            var warehouse = _warehouses.Get(warehouseId);
            if (warehouse is null || !warehouse.IsActive)
                throw new ArgumentException("Magazyn nie istnieje lub nie jest aktywny.");

            employee.Warehouse = warehouse;
            _uow.SaveChanges();
            return true;
        }

        public bool RemoveFromWarehouse(Guid employeeId) {
            var employee = _employees.Get(employeeId);
            if (employee is null || !employee.IsActive)
                return false;

            employee.Warehouse = null;
            _uow.SaveChanges();
            return true;
        }

        public bool Delete(Guid id) {
            var employee = _employees.Get(id);
            if (employee is null)
                return false;

            // Zamiast fizycznego usunięcia, deaktywujemy
            employee.IsActive = false;
            _uow.SaveChanges();
            return true;
        }
    }
}
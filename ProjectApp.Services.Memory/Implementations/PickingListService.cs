// ProjectApp.Services.Memory/PickingListService.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;
using ProjectApp.DataModel.Enums;
using ProjectApp.ServiceAbstractions;

namespace ProjectApp.Services {
    public class PickingListService : IPickingListService {
        private readonly IPickingListRepository _pickingLists;
        private readonly IOrderRepository _orders;
        private readonly IEmployeeRepository _employees;
        private readonly IUnitOfWork _uow;

        public PickingListService(IPickingListRepository pickingLists, IOrderRepository orders,
                                IEmployeeRepository employees, IUnitOfWork uow) {
            _pickingLists = pickingLists;
            _orders = orders;
            _employees = employees;
            _uow = uow;
        }

        public Guid CreatePickingList(Guid orderId, Guid employeeId) {
            var order = _orders.Get(orderId);
            if (order is null || order.Status != OrderStatus.Processing)
                throw new InvalidOperationException("Zamówienie nie istnieje lub nie jest w stanie 'Processing'.");

            var employee = _employees.Get(employeeId);
            if (employee is null || !employee.IsActive)
                throw new ArgumentException("Pracownik nie istnieje lub nie jest aktywny.");

            // Sprawdzenie czy już istnieje picking list dla tego zamówienia
            if (_pickingLists.Query().Any(pl => pl.Order.Id == orderId))
                throw new InvalidOperationException("Dla tego zamówienia już istnieje lista pobrania.");

            var pickingList = new PickingList {
                Order = order,
                Employee = employee,
                CreationDate = DateTime.Now,
                Status = PickingStatus.Pending
            };

            _pickingLists.Add(pickingList);

            // Aktualizacja statusu zamówienia
            order.Status = OrderStatus.Picking;
            _uow.SaveChanges();
            return pickingList.Id;
        }

        public PickingList? Get(Guid id) => _pickingLists.Get(id);

        public IReadOnlyList<PickingList> GetAll() => _pickingLists.Query()
            .OrderByDescending(pl => pl.CreationDate)
            .ToList();

        public IReadOnlyList<PickingList> GetByEmployee(Guid employeeId) => _pickingLists.Query()
            .Where(pl => pl.Employee.Id == employeeId)
            .OrderByDescending(pl => pl.CreationDate)
            .ToList();

        public IReadOnlyList<PickingList> GetByStatus(PickingStatus status) => _pickingLists.Query()
            .Where(pl => pl.Status == status)
            .OrderByDescending(pl => pl.CreationDate)
            .ToList();

        public IReadOnlyList<PickingList> GetByOrder(Guid orderId) => _pickingLists.Query()
            .Where(pl => pl.Order.Id == orderId)
            .OrderByDescending(pl => pl.CreationDate)
            .ToList();

        public bool UpdateStatus(Guid pickingListId, PickingStatus newStatus) {
            var pickingList = _pickingLists.Get(pickingListId);
            if (pickingList is null)
                return false;

            pickingList.Status = newStatus;

            // Jeśli lista jest ukończona, aktualizuj status zamówienia
            if (newStatus == PickingStatus.Completed) {
                pickingList.Order.Status = OrderStatus.Packed;
            }

            _uow.SaveChanges();
            return true;
        }

        public bool AssignEmployee(Guid pickingListId, Guid employeeId) {
            var pickingList = _pickingLists.Get(pickingListId);
            if (pickingList is null)
                return false;

            var employee = _employees.Get(employeeId);
            if (employee is null || !employee.IsActive)
                throw new ArgumentException("Pracownik nie istnieje lub nie jest aktywny.");

            pickingList.Employee = employee;
            _uow.SaveChanges();
            return true;
        }

        public bool Delete(Guid id) {
            var pickingList = _pickingLists.Get(id);
            if (pickingList is null)
                return false;

            // Przywróć status zamówienia
            pickingList.Order.Status = OrderStatus.Processing;

            _pickingLists.Remove(pickingList);
            _uow.SaveChanges();
            return true;
        }
    }
}
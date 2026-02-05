// ProjectApp.ServiceAbstractions/IEmployeeService.cs
using ProjectApp.DataModel;

namespace ProjectApp.ServiceAbstractions {
    public interface IEmployeeService {
        Guid CreateEmployee(string login, string passwordHash, string email, string firstName, string lastName,
                           DateTime hireDate, string position, Guid? warehouseId);
        Employee? Get(Guid id);
        IReadOnlyList<Employee> GetAll();
        IReadOnlyList<Employee> GetByWarehouse(Guid warehouseId);
        bool UpdatePosition(Guid id, string newPosition);
        bool AssignToWarehouse(Guid employeeId, Guid warehouseId);
        bool RemoveFromWarehouse(Guid employeeId);
        bool Delete(Guid id);
    }
}
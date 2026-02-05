// ProjectApp.Abstractions/IEmployeeRepository.cs
using ProjectApp.DataModel;

namespace ProjectApp.Abstractions {
    public interface IEmployeeRepository {
        IQueryable<Employee> Query();
        Employee? Get(Guid id);
        void Add(Employee entity);
        void Remove(Employee entity);
    }
}
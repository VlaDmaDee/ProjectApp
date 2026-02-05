// ProjectApp.DataAccess.Memory/Repositories/EmployeeRepositoryMemory.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;

namespace ProjectApp.DataAccess.Memory.Repositories {
    public class EmployeeRepositoryMemory : RepositoryMemoryBase<Employee>, IEmployeeRepository {
        protected override List<Employee> Entities => _db.Employees;
        public EmployeeRepositoryMemory(MemoryDbContext db) : base(db) { }
    }
}
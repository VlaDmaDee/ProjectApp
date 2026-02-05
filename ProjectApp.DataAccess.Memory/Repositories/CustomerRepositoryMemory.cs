// ProjectApp.DataAccess.Memory/Repositories/CustomerRepositoryMemory.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;

namespace ProjectApp.DataAccess.Memory.Repositories {
    public class CustomerRepositoryMemory : RepositoryMemoryBase<Customer>, ICustomerRepository {
        protected override List<Customer> Entities => _db.Customers;
        public CustomerRepositoryMemory(MemoryDbContext db) : base(db) { }
    }
}
// ProjectApp.DataAccess.Memory/Repositories/OrderRepositoryMemory.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;

namespace ProjectApp.DataAccess.Memory.Repositories {
    public class OrderRepositoryMemory : RepositoryMemoryBase<Order>, IOrderRepository {
        protected override List<Order> Entities => _db.Orders;
        public OrderRepositoryMemory(MemoryDbContext db) : base(db) { }
    }
}
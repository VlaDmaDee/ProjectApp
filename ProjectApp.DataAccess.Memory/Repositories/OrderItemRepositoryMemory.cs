// ProjectApp.DataAccess.Memory/Repositories/OrderItemRepositoryMemory.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;

namespace ProjectApp.DataAccess.Memory.Repositories {
    public class OrderItemRepositoryMemory : RepositoryMemoryBase<OrderItem>, IOrderItemRepository {
        protected override List<OrderItem> Entities => _db.OrderItems;
        public OrderItemRepositoryMemory(MemoryDbContext db) : base(db) { }
    }
}
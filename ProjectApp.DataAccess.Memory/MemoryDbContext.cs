// ProjectApp.DataAccess.Memory/MemoryDbContext.cs
using ProjectApp.DataModel;

namespace ProjectApp.DataAccess.Memory {
    public class MemoryDbContext {
        // "DbSety" - zwyk³e listy
        public List<User> Users { get; } = new();
        public List<Employee> Employees { get; } = new();
        public List<Warehouse> Warehouses { get; } = new();
        public List<Product> Products { get; } = new();
        public List<StockLevel> StockLevels { get; } = new();
        public List<Customer> Customers { get; } = new();
        public List<Order> Orders { get; } = new();
        public List<OrderItem> OrderItems { get; } = new();
        public List<PickingList> PickingLists { get; } = new();
        public List<AuditLog> AuditLogs { get; } = new();

        // "SaveChanges" - w pamiêci nic nie robi
        public int SaveChanges() => 0;
    }
}
// ProjectApp.DataModel/Warehouse.cs
namespace ProjectApp.DataModel {
    public class Warehouse {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public decimal TotalCapacity { get; set; }
        public decimal UsedCapacity { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<Employee> Employees { get; } = new List<Employee>();
        public ICollection<StockLevel> StockLevels { get; } = new List<StockLevel>();
    }
}
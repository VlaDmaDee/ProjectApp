// ProjectApp.DataModel/Product.cs
namespace ProjectApp.DataModel {
    public class Product {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string SKU { get; set; } = "";
        public decimal Weight { get; set; }
        public string Dimensions { get; set; } = "";
        public bool IsActive { get; set; } = true;

        public ICollection<StockLevel> StockLevels { get; } = new List<StockLevel>();
        public ICollection<OrderItem> OrderItems { get; } = new List<OrderItem>();
    }
}
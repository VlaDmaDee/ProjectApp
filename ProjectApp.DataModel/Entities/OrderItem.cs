// ProjectApp.DataModel/OrderItem.cs
namespace ProjectApp.DataModel {
    public class OrderItem {
        public Guid Id { get; init; } = Guid.NewGuid();
        public int QuantityOrdered { get; set; }
        public decimal UnitPrice { get; set; }

        public Order Order { get; set; } = default!;
        public Product Product { get; set; } = default!;
    }
}
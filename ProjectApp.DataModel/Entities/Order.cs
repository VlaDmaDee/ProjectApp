// ProjectApp.DataModel/Order.cs
using ProjectApp.DataModel.Enums;

namespace ProjectApp.DataModel {
    public class Order {
        public Guid Id { get; init; } = Guid.NewGuid();
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalValue { get; set; }
        public string ShippingAddress { get; set; } = "";

        public Customer Customer { get; set; } = default!;
        public ICollection<OrderItem> OrderItems { get; } = new List<OrderItem>();
        public PickingList? PickingList { get; set; }

        public string ProductsSummary {
            get {
                if (OrderItems == null || !OrderItems.Any()) return "Brak pozycji";

                // Pobieramy nazwy produktów i ilości
                var summary = OrderItems.Select(i => $"{i.Product?.Name ?? "Produkt"} ({i.QuantityOrdered} szt.)");
                return string.Join(", ", summary);
            }
        }
    }
}
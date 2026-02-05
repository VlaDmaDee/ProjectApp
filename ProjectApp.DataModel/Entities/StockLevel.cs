// ProjectApp.DataModel/StockLevel.cs
namespace ProjectApp.DataModel {
    public class StockLevel {
        public Guid Id { get; init; } = Guid.NewGuid();
        public Warehouse Warehouse { get; set; } = default!;
        public Product Product { get; set; } = default!;
        public int QuantityOnHand { get; set; }
        public int ReservedQuantity { get; set; }
        public string Location { get; set; } = "";
        public int MinStockLevel { get; set; }

        public int AvailableQuantity => QuantityOnHand - ReservedQuantity;
    }
}
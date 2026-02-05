// ProjectApp.Services.Memory/OrderItemService.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;
using ProjectApp.DataModel.Enums;
using ProjectApp.ServiceAbstractions;

namespace ProjectApp.Services {
    public class OrderItemService : IOrderItemService {
        private readonly IOrderItemRepository _orderItems;
        private readonly IOrderRepository _orders;
        private readonly IProductRepository _products;
        private readonly IUnitOfWork _uow;

        public OrderItemService(IOrderItemRepository orderItems, IOrderRepository orders,
                               IProductRepository products, IUnitOfWork uow) {
            _orderItems = orderItems;
            _orders = orders;
            _products = products;
            _uow = uow;
        }

        public OrderItem? Get(Guid id) => _orderItems.Get(id);

        public IReadOnlyList<OrderItem> GetAll() => _orderItems.Query()
            .OrderByDescending(oi => oi.Order.OrderDate)
            .ToList();

        public IReadOnlyList<OrderItem> GetByOrder(Guid orderId) => _orderItems.Query()
            .Where(oi => oi.Order.Id == orderId)
            .OrderBy(oi => oi.Product.Name)
            .ToList();

        public IReadOnlyList<OrderItem> GetByProduct(Guid productId) => _orderItems.Query()
            .Where(oi => oi.Product.Id == productId)
            .OrderByDescending(oi => oi.Order.OrderDate)
            .ToList();

        public bool UpdateQuantity(Guid orderItemId, int newQuantity) {
            if (newQuantity <= 0)
                throw new ArgumentException("Ilość musi być większa od zera.", nameof(newQuantity));

            var orderItem = _orderItems.Get(orderItemId);
            if (orderItem is null || orderItem.Order.Status != OrderStatus.New)
                return false;

            var oldQuantity = orderItem.QuantityOrdered;
            var unitPrice = orderItem.UnitPrice;

            orderItem.QuantityOrdered = newQuantity;
            orderItem.Order.TotalValue += (newQuantity - oldQuantity) * unitPrice;

            _uow.SaveChanges();
            return true;
        }

        public bool UpdateUnitPrice(Guid orderItemId, decimal newUnitPrice) {
            if (newUnitPrice <= 0)
                throw new ArgumentException("Cena jednostkowa musi być większa od zera.", nameof(newUnitPrice));

            var orderItem = _orderItems.Get(orderItemId);
            if (orderItem is null || orderItem.Order.Status != OrderStatus.New)
                return false;

            var oldUnitPrice = orderItem.UnitPrice;
            var quantity = orderItem.QuantityOrdered;

            orderItem.UnitPrice = newUnitPrice;
            orderItem.Order.TotalValue += (newUnitPrice - oldUnitPrice) * quantity;

            _uow.SaveChanges();
            return true;
        }

        public bool Delete(Guid id) {
            var orderItem = _orderItems.Get(id);
            if (orderItem is null || orderItem.Order.Status != OrderStatus.New)
                return false;

            // Odejmij wartość od zamówienia
            orderItem.Order.TotalValue -= orderItem.QuantityOrdered * orderItem.UnitPrice;

            _orderItems.Remove(orderItem);
            _uow.SaveChanges();
            return true;
        }

        public decimal CalculateTotalValue(Guid orderId) {
            var orderItems = GetByOrder(orderId);
            return orderItems.Sum(oi => oi.QuantityOrdered * oi.UnitPrice);
        }
    }
}
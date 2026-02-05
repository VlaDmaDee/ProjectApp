using ProjectApp.Abstractions;
using ProjectApp.DataModel;
using ProjectApp.DataModel.Enums;
using ProjectApp.ServiceAbstractions;

namespace ProjectApp.Services {
    public class OrderService : IOrderService {
        private readonly IOrderRepository _orders;
        private readonly ICustomerRepository _customers;
        private readonly IProductRepository _products;
        private readonly IOrderItemRepository _orderItems;
        private readonly IUnitOfWork _uow;
        private readonly IUserContext _userContext;
        private readonly IAuditLogService _auditLogService;

        // Pole serwisu stanów
        private readonly IStockLevelService _stockLevelService;

        public OrderService(IOrderRepository orders,
                            ICustomerRepository customers,
                            IProductRepository products,
                            IOrderItemRepository orderItems,
                            IUnitOfWork uow,
                            IAuditLogService auditLogService,
                            IUserContext userContext,
                            IStockLevelService stockLevelService) // <--- Parametr wchodzi tutaj
        {
            _orders = orders;
            _customers = customers;
            _products = products;
            _orderItems = orderItems;
            _uow = uow;
            _auditLogService = auditLogService;
            _userContext = userContext;

           
            _stockLevelService = stockLevelService;
        }

        public Guid CreateOrder(Guid customerId, string shippingAddress) {
            var customer = _customers.Get(customerId);
            if (customer is null || !customer.IsActive)
                throw new ArgumentException("Klient nie istnieje lub nie jest aktywny.");

            if (string.IsNullOrWhiteSpace(shippingAddress))
                throw new ArgumentException("Adres dostawy jest wymagany.", nameof(shippingAddress));

            var order = new Order {
                Customer = customer,
                ShippingAddress = shippingAddress.Trim(),
                OrderDate = DateTime.Now,
                Status = OrderStatus.New,
                TotalValue = 0
            };
            _orders.Add(order);
            _uow.SaveChanges();

            _auditLogService.Log("Create", "Order", $"Utworzono zamówienie #{order.Id}", _userContext.CurrentUser);
            return order.Id;
        }

        public Order? Get(Guid id) => _orders.Get(id);

        public IReadOnlyList<Order> GetAll() => _orders.Query()
            .OrderByDescending(o => o.OrderDate)
            .ToList();

        public IReadOnlyList<Order> GetByCustomer(Guid customerId) => _orders.Query()
            .Where(o => o.Customer.Id == customerId)
            .OrderByDescending(o => o.OrderDate)
            .ToList();

        public IReadOnlyList<Order> GetByStatus(OrderStatus status) => _orders.Query()
            .Where(o => o.Status == status)
            .OrderByDescending(o => o.OrderDate)
            .ToList();

        public bool AddOrderItem(Guid orderId, Guid productId, int quantity, decimal unitPrice) {
            var order = _orders.Get(orderId);
            if (order == null || order.Status != OrderStatus.New) return false;

            var product = _products.Get(productId);
            if (product == null) throw new ArgumentException("Produkt nie istnieje");

            // --- REZERWACJA STANU ---
            // Wywo³ujemy metodê serwisu stanów. Jeœli brakuje towaru, rzuci wyj¹tek.
            _stockLevelService.DecreaseStock(productId, quantity);
            // ------------------------

            var item = new OrderItem {
                Id = Guid.NewGuid(),    
                Order = order,
                Product = product,
                QuantityOrdered = quantity,
                UnitPrice = unitPrice
            };

            _orderItems.Add(item);
            order.OrderItems.Add(item);
            order.TotalValue += quantity * unitPrice;

            _uow.SaveChanges();

            _auditLogService.Log("Add Item", "Order",
                $"Dodano {product.Name} (x{quantity}) do zamówienia. Stan zarezerwowany.",
                _userContext.CurrentUser);

            return true;
        }

        public bool UpdateStatus(Guid orderId, OrderStatus newStatus) {
            var order = _orders.Get(orderId);
            if (order is null) return false;

            order.Status = newStatus;
            _uow.SaveChanges();
            return true;
        }

        public bool UpdateTotalValue(Guid orderId, decimal totalValue) {
            if (totalValue < 0) throw new ArgumentException("Wartoœæ ca³kowita nie mo¿e byæ ujemna.");
            var order = _orders.Get(orderId);
            if (order is null) return false;

            order.TotalValue = totalValue;
            _uow.SaveChanges();
            return true;
        }

        public bool Delete(Guid id) {
            var order = _orders.Get(id);
            if (order is null) return false;

            if (order.Status != OrderStatus.New)
                throw new InvalidOperationException("Mo¿na usun¹æ tylko nowe zamówienia.");

            _orders.Remove(order);
            _uow.SaveChanges();
            return true;
        }
    }
}
using ProjectApp.Console.Helpers;
using ProjectApp.DataModel;
using ProjectApp.DataModel.Enums;
using ProjectApp.ServiceAbstractions;
using System.Text;

namespace ProjectApp.Console.UI {
    public class OrderMenu {
        private readonly IOrderService _orderService;
        private readonly ICustomerService _customerService;
        private readonly IProductService _productService;

        public OrderMenu(IOrderService orderService, ICustomerService customerService, IProductService productService) {
            _orderService = orderService;
            _customerService = customerService;
            _productService = productService;
        }

        public void Run() {
            while (true) {
                System.Console.OutputEncoding = Encoding.UTF8;
                System.Console.InputEncoding = Encoding.UTF8;
                System.Console.Clear();
                System.Console.WriteLine("=== ZAMÓWIENIA ===");
                System.Console.WriteLine("1) Pokaż wszystkie zamówienia");
                System.Console.WriteLine("2) Utwórz nowe zamówienie");
                System.Console.WriteLine("3) Wyszukaj zamówienia po kliencie");
                System.Console.WriteLine("4) Wyszukaj zamówienia po statusie");
                System.Console.WriteLine("5) Szczegóły zamówienia / edycja");
                System.Console.WriteLine("0) Powrót");
                System.Console.Write("Wybierz opcję: ");
                var key = System.Console.ReadKey();
                System.Console.WriteLine();

                switch (key.KeyChar) {
                    case '1':
                        ShowAllOrders();
                        ConsoleHelpers.Pause();
                        break;
                    case '2':
                        CreateOrder();
                        ConsoleHelpers.Pause();
                        break;
                    case '3':
                        SearchOrdersByCustomer();
                        ConsoleHelpers.Pause();
                        break;
                    case '4':
                        SearchOrdersByStatus();
                        ConsoleHelpers.Pause();
                        break;
                    case '5':
                        OrderDetailsMenu();
                        break;
                    case '0':
                        return;
                    default:
                        System.Console.WriteLine("Nieznana opcja.");
                        ConsoleHelpers.Pause();
                        break;
                }
            }
        }

        private void ShowAllOrders() {
            var orders = _orderService.GetAll();
            if (!orders.Any()) {
                System.Console.WriteLine("Brak zamówień.");
                return;
            }

            System.Console.WriteLine("\n--- Wszystkie zamówienia ---");
            foreach (var order in orders) {
                System.Console.WriteLine($"[{order.Id}] Data: {order.OrderDate:yyyy-MM-dd HH:mm} | " +
                                       $"Klient: {order.Customer.CompanyName} | " +
                                       $"Status: {order.Status} | " +
                                       $"Wartość: {order.TotalValue:C}");
            }
        }

        private void CreateOrder() {
            // Wybierz klienta
            var customers = _customerService.GetAll().ToList();
            if (!customers.Any()) {
                System.Console.WriteLine("Brak klientów. Najpierw dodaj klienta.");
                return;
            }

            System.Console.WriteLine("\n--- Wybierz klienta ---");
            for (int i = 0; i < customers.Count; i++) {
                System.Console.WriteLine($"{i + 1}) {customers[i].CompanyName}");
            }

            int customerIdx = ConsoleHelpers.ReadIndex($"Wybierz numer klienta (1..{customers.Count}): ", customers.Count);
            if (customerIdx < 0) {
                System.Console.WriteLine("Nieprawidłowy numer.");
                return;
            }

            System.Console.Write("Podaj adres dostawy: ");
            var shippingAddress = System.Console.ReadLine() ?? string.Empty;

            try {
                var orderId = _orderService.CreateOrder(customers[customerIdx].Id, shippingAddress);
                System.Console.WriteLine($"Utworzono zamówienie. ID: {orderId}");

                // Dodawanie pozycji do zamówienia
                bool addMoreItems = true;
                while (addMoreItems) {
                    System.Console.Write("\nCzy chcesz dodać pozycję do zamówienia? (T/N): ");
                    var response = System.Console.ReadKey();
                    System.Console.WriteLine();

                    if (response.KeyChar == 'T' || response.KeyChar == 't') {
                        AddOrderItem(orderId);
                    } else {
                        addMoreItems = false;
                    }
                }
            } catch (Exception ex) {
                System.Console.WriteLine($"Błąd: {ex.Message}");
            }
        }

        private void AddOrderItem(Guid orderId) {
            var products = _productService.GetAll().ToList();
            if (!products.Any()) {
                System.Console.WriteLine("Brak produktów.");
                return;
            }

            System.Console.WriteLine("\n--- Dostępne produkty ---");
            for (int i = 0; i < products.Count; i++) {
                System.Console.WriteLine($"{i + 1}) {products[i].Name} | SKU: {products[i].SKU}");
            }

            int productIdx = ConsoleHelpers.ReadIndex($"Wybierz numer produktu (1..{products.Count}): ", products.Count);
            if (productIdx < 0) {
                System.Console.WriteLine("Nieprawidłowy numer.");
                return;
            }

            System.Console.Write("Podaj ilość: ");
            if (!int.TryParse(System.Console.ReadLine(), out int quantity) || quantity <= 0) {
                System.Console.WriteLine("Nieprawidłowa ilość.");
                return;
            }

            System.Console.Write("Podaj cenę jednostkową: ");
            if (!decimal.TryParse(System.Console.ReadLine(), out decimal unitPrice) || unitPrice <= 0) {
                System.Console.WriteLine("Nieprawidłowa cena.");
                return;
            }

            try {
                if (_orderService.AddOrderItem(orderId, products[productIdx].Id, quantity, unitPrice)) {
                    System.Console.WriteLine("Dodano pozycję do zamówienia.");
                } else {
                    System.Console.WriteLine("Nie udało się dodać pozycji.");
                }
            } catch (Exception ex) {
                System.Console.WriteLine($"Błąd: {ex.Message}");
            }
        }

        private void SearchOrdersByCustomer() {
            var customers = _customerService.GetAll().ToList();
            if (!customers.Any()) {
                System.Console.WriteLine("Brak klientów.");
                return;
            }

            System.Console.WriteLine("\n--- Wybierz klienta ---");
            for (int i = 0; i < customers.Count; i++) {
                System.Console.WriteLine($"{i + 1}) {customers[i].CompanyName}");
            }

            int customerIdx = ConsoleHelpers.ReadIndex($"Wybierz numer klienta (1..{customers.Count}): ", customers.Count);
            if (customerIdx < 0) {
                System.Console.WriteLine("Nieprawidłowy numer.");
                return;
            }

            var orders = _orderService.GetByCustomer(customers[customerIdx].Id);
            if (!orders.Any()) {
                System.Console.WriteLine($"Brak zamówień dla klienta {customers[customerIdx].CompanyName}");
                return;
            }

            System.Console.WriteLine($"\n--- Zamówienia klienta: {customers[customerIdx].CompanyName} ---");
            foreach (var order in orders) {
                System.Console.WriteLine($"[{order.Id}] Data: {order.OrderDate:yyyy-MM-dd HH:mm} | " +
                                       $"Status: {order.Status} | " +
                                       $"Wartość: {order.TotalValue:C}");
            }
        }

        private void SearchOrdersByStatus() {
            System.Console.WriteLine("\n--- Wybierz status ---");
            var statuses = Enum.GetValues<OrderStatus>();
            for (int i = 0; i < statuses.Length; i++) {
                System.Console.WriteLine($"{i + 1}) {statuses[i]}");
            }

            System.Console.Write($"Wybierz numer statusu (1..{statuses.Length}): ");
            if (!int.TryParse(System.Console.ReadLine(), out int statusIdx) ||
                statusIdx < 1 || statusIdx > statuses.Length) {
                System.Console.WriteLine("Nieprawidłowy numer.");
                return;
            }

            var selectedStatus = statuses[statusIdx - 1];
            var orders = _orderService.GetByStatus(selectedStatus);

            if (!orders.Any()) {
                System.Console.WriteLine($"Brak zamówień ze statusem: {selectedStatus}");
                return;
            }

            System.Console.WriteLine($"\n--- Zamówienia ze statusem: {selectedStatus} ---");
            foreach (var order in orders) {
                System.Console.WriteLine($"[{order.Id}] Data: {order.OrderDate:yyyy-MM-dd HH:mm} | " +
                                       $"Klient: {order.Customer.CompanyName} | " +
                                       $"Wartość: {order.TotalValue:C}");
            }
        }

        private void OrderDetailsMenu() {
            var orders = _orderService.GetAll().ToList();
            if (!orders.Any()) {
                System.Console.WriteLine("Brak zamówień.");
                ConsoleHelpers.Pause();
                return;
            }

            System.Console.WriteLine("\n--- Zamówienia ---");
            for (int i = 0; i < orders.Count; i++) {
                var order = orders[i];
                System.Console.WriteLine($"{i + 1}) [{order.OrderDate:yyyy-MM-dd}] {order.Customer.CompanyName} - {order.Status} - {order.TotalValue:C}");
            }

            int idx = ConsoleHelpers.ReadIndex($"Wybierz numer zamówienia (1..{orders.Count}): ", orders.Count);
            if (idx < 0) {
                System.Console.WriteLine("Nieprawidłowy numer.");
                ConsoleHelpers.Pause();
                return;
            }

            var orderId = orders[idx].Id;
            OrderDetailsInner(orderId);
        }

        private void OrderDetailsInner(Guid orderId) {
            while (true) {
                var order = _orderService.Get(orderId);
                if (order is null) {
                    System.Console.WriteLine("Zamówienie nie istnieje.");
                    ConsoleHelpers.Pause();
                    return;
                }

                System.Console.Clear();
                System.Console.WriteLine($"=== ZAMÓWIENIE #{orderId} ===");
                System.Console.WriteLine($"Data zamówienia: {order.OrderDate:yyyy-MM-dd HH:mm}");
                System.Console.WriteLine($"Klient: {order.Customer.CompanyName}");
                System.Console.WriteLine($"Status: {order.Status}");
                System.Console.WriteLine($"Adres dostawy: {order.ShippingAddress}");
                System.Console.WriteLine($"Wartość całkowita: {order.TotalValue:C}");

                System.Console.WriteLine("\n--- Pozycje zamówienia ---");
                if (order.OrderItems.Any()) {
                    foreach (var item in order.OrderItems) {
                        System.Console.WriteLine($"  • {item.Product.Name} ({item.Product.SKU}): " +
                                               $"{item.QuantityOrdered} x {item.UnitPrice:C} = " +
                                               $"{item.QuantityOrdered * item.UnitPrice:C}");
                    }
                } else {
                    System.Console.WriteLine("  Brak pozycji");
                }

                System.Console.WriteLine();
                System.Console.WriteLine("1) Dodaj pozycję");
                System.Console.WriteLine("2) Zmień status");
                System.Console.WriteLine("3) Usuń zamówienie (tylko nowe)");
                System.Console.WriteLine("0) Powrót");
                System.Console.Write("Wybierz opcję: ");
                var key = System.Console.ReadKey();
                System.Console.WriteLine();

                switch (key.KeyChar) {
                    case '1':
                        AddOrderItem(orderId);
                        ConsoleHelpers.Pause();
                        break;
                    case '2':
                        ChangeOrderStatus(orderId);
                        ConsoleHelpers.Pause();
                        break;
                    case '3':
                        if (order.Status == OrderStatus.New) {
                            if (_orderService.Delete(orderId))
                                System.Console.WriteLine("Zamówienie zostało usunięte.");
                            else
                                System.Console.WriteLine("Nie udało się usunąć zamówienia.");
                        } else {
                            System.Console.WriteLine("Można usunąć tylko nowe zamówienia.");
                        }
                        ConsoleHelpers.Pause();
                        return;
                    case '0':
                        return;
                    default:
                        System.Console.WriteLine("Nieznana opcja.");
                        ConsoleHelpers.Pause();
                        break;
                }
            }
        }

        private void ChangeOrderStatus(Guid orderId) {
            System.Console.WriteLine("\n--- Dostępne statusy ---");
            var statuses = Enum.GetValues<OrderStatus>();
            for (int i = 0; i < statuses.Length; i++) {
                System.Console.WriteLine($"{i + 1}) {statuses[i]}");
            }

            System.Console.Write($"Wybierz nowy status (1..{statuses.Length}): ");
            if (!int.TryParse(System.Console.ReadLine(), out int statusIdx) ||
                statusIdx < 1 || statusIdx > statuses.Length) {
                System.Console.WriteLine("Nieprawidłowy numer.");
                return;
            }

            var newStatus = statuses[statusIdx - 1];
            if (_orderService.UpdateStatus(orderId, newStatus)) {
                System.Console.WriteLine($"Status zmieniony na: {newStatus}");
            } else {
                System.Console.WriteLine("Nie udało się zmienić statusu.");
            }
        }
    }
}
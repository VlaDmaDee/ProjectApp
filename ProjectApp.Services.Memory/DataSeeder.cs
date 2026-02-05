using ProjectApp.DataModel;
using ProjectApp.DataModel.Enums;
using ProjectApp.ServiceAbstractions;

namespace ProjectApp.Services {
    public class DataSeeder : IDataSeeder {
        private readonly IWarehouseService _warehouseService;
        private readonly IProductService _productService;
        private readonly ICustomerService _customerService;
        private readonly IEmployeeService _employeeService;
        private readonly IOrderService _orderService;
        private readonly IPickingListService _pickingListService;
        private readonly IStockLevelService _stockLevelService;
        private readonly IAuditLogService _auditLogService;
        private readonly IUserService _userService;

        public DataSeeder(
            IWarehouseService warehouseService,
            IProductService productService,
            ICustomerService customerService,
            IEmployeeService employeeService,
            IOrderService orderService,
            IPickingListService pickingListService,
            IStockLevelService stockLevelService,
            IAuditLogService auditLogService, IUserService userService) {
            _warehouseService = warehouseService;
            _productService = productService;
            _customerService = customerService;
            _employeeService = employeeService;
            _orderService = orderService;
            _pickingListService = pickingListService;
            _stockLevelService = stockLevelService;
            _auditLogService = auditLogService;
            _userService = userService;
        }

        public SeedResult Seed() {
            var auditLogIds = new List<Guid>();

            // --- 1. TWORZENIE ADMINA W BAZIE ---
            // Tworzymy admina fizycznie w bazie, żebyś mógł się zalogować
            // Login: admin, Hasło: admin
            var adminId = _userService.Create("admin", "admin", "admin@system.pl", "System", "Administrator", RoleEnum.Admin);

            // Pobieramy obiekt admina, żeby użyć go do logów
            var adminUser = _userService.Get(adminId)!;

            // --- Magazyny ---
            var w1Id = _warehouseService.Create("Magazyn Centralny", "ul. Przemysłowa 1, Warszawa", 10000);
            var w2Id = _warehouseService.Create("Magazyn Regionalny", "ul. Logistyczna 15, Kraków", 5000);

            auditLogIds.Add(_auditLogService.Log("Create", "Warehouse", $"Utworzono magazyn Centralny (ID: {w1Id})", adminUser));
            auditLogIds.Add(_auditLogService.Log("Create", "Warehouse", $"Utworzono magazyn Regionalny (ID: {w2Id})", adminUser));

            // --- Produkty ---
            var p1Id = _productService.Create("Laptop Dell XPS 15", "DELL-XPS15-2024", 1.8m, "35.5x23.5x1.8 cm");
            var p2Id = _productService.Create("Smartphone Samsung S24", "SAMSUNG-S24-BLACK", 0.167m, "14.7x7.1x0.76 cm");
            var p3Id = _productService.Create("Monitor Dell 27\"", "DELL-27-4K", 5.2m, "61.2x36.5x18.9 cm");
            var p4Id = _productService.Create("Klawiatura mechaniczna", "KEYBOARD-MECH-RGB", 0.85m, "44x13.7x3.5 cm");

            auditLogIds.Add(_auditLogService.Log("Create", "Product", $"Utworzono produkt Laptop Dell XPS 15 (ID: {p1Id})", adminUser));
            auditLogIds.Add(_auditLogService.Log("Create", "Product", $"Utworzono produkt Smartphone Samsung S24 (ID: {p2Id})", adminUser));

            // --- Klienci ---
            var c1Id = _customerService.Create("ABC Sp. z o.o.", "ul. Biznesowa 123, Gdańsk", "1234567890", "kontakt@abc.pl", "+48 123 456 789");
            var c2Id = _customerService.Create("XYZ SA", "al. Jerozolimskie 200, Warszawa", "0987654321", "zamowienia@xyz.pl", "+48 987 654 321");

            auditLogIds.Add(_auditLogService.Log("Create", "Customer", $"Utworzono klienta ABC Sp. z o.o. (ID: {c1Id})", adminUser));



            // --- Pracownicy ---
            var e1Id = _employeeService.CreateEmployee("jan.nowak", "hashed_password_123", "jan.nowak@firma.pl",
                                                      "Jan", "Nowak", new DateTime(2020, 3, 15), "Kierownik magazynu", w1Id);
            var e2Id = _employeeService.CreateEmployee("anna.kowalska", "hashed_password_456", "anna.kowalska@firma.pl",
                                                      "Anna", "Kowalska", new DateTime(2021, 6, 1), "Magazynier", w1Id);

            auditLogIds.Add(_auditLogService.Log("Create", "Employee", $"Utworzono pracownika Jan Nowak (ID: {e1Id})", adminUser));

            // --- Poziomy magazynowe ---
            var sl1Id = _stockLevelService.CreateStockLevel(w1Id, p1Id, "A-01-01", 10);
            var sl2Id = _stockLevelService.CreateStockLevel(w1Id, p2Id, "A-01-02", 50);
            var sl3Id = _stockLevelService.CreateStockLevel(w2Id, p1Id, "B-01-01", 5);
            var sl4Id = _stockLevelService.CreateStockLevel(w2Id, p3Id, "B-01-02", 15);

            // Aktualizuj ilości
            _stockLevelService.UpdateQuantity(sl1Id, 25);
            _stockLevelService.UpdateQuantity(sl2Id, 100); 
            _stockLevelService.UpdateQuantity(sl3Id, 8); 
            _stockLevelService.UpdateQuantity(sl4Id, 20); 

            auditLogIds.Add(_auditLogService.Log("Create", "StockLevel", $"Utworzono stan magazynowy dla laptopów w magazynie centralnym", adminUser));

            // --- Zamówienia ---
            var order1Id = _orderService.CreateOrder(c1Id, "ul. Biznesowa 123, Gdańsk");
            _orderService.AddOrderItem(order1Id, p1Id, 2, 5499.99m); 
            _orderService.AddOrderItem(order1Id, p2Id, 5, 3999.00m); 

            // Zarezerwuj produkty
            _stockLevelService.UpdateReservedQuantity(sl1Id, 2);
            _stockLevelService.UpdateReservedQuantity(sl2Id, 5);

            _orderService.UpdateStatus(order1Id, OrderStatus.Processing);

            auditLogIds.Add(_auditLogService.Log("Create", "Order", $"Utworzono zamówienie #{order1Id} dla klienta ABC Sp. z o.o.", adminUser));

            // --- Listy kompletacyjne ---
            var pickingList1Id = _pickingListService.CreatePickingList(order1Id, e1Id);
            _pickingListService.UpdateStatus(pickingList1Id, PickingStatus.InProgress);

            auditLogIds.Add(_auditLogService.Log("Create", "PickingList", $"Utworzono listę kompletacyjną dla zamówienia #{order1Id}", adminUser));

            // --- Dodatkowe logi audytowe ---
            auditLogIds.Add(_auditLogService.Log("System", "Application", "Uruchomiono seeding danych początkowych", adminUser, "127.0.0.1"));
            auditLogIds.Add(_auditLogService.Log("Update", "Order", $"Zmieniono status zamówienia #{order1Id} na Processing", adminUser));
            auditLogIds.Add(_auditLogService.Log("Update", "StockLevel", "Zarezerwowano produkty dla zamówienia", adminUser));

            return new SeedResult {
                Warehouse1Id = w1Id,
                Warehouse2Id = w2Id,
                Product1Id = p1Id,
                Product2Id = p2Id,
                Product3Id = p3Id,
                Product4Id = p4Id,
                Customer1Id = c1Id,
                Customer2Id = c2Id,
                Employee1Id = e1Id,
                Employee2Id = e2Id,
                Order1Id = order1Id,
                PickingList1Id = pickingList1Id,
                AuditLogIds = auditLogIds
            };
        }
    }
}


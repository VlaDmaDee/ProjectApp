using ProjectApp.Abstractions;
using ProjectApp.DataAccess.Memory;
using ProjectApp.DataAccess.Memory.Repositories;
using ProjectApp.ServiceAbstractions;
using ProjectApp.Services;
using Serilog;
using System.Text;

namespace ProjectApp.Console {
    internal class Program {
        static void Main(string[] args) {
            // Ustawienie kodowania dla polskich znaków
            System.Console.OutputEncoding = Encoding.UTF8;
            System.Console.InputEncoding = Encoding.UTF8;

            // Konfiguracja Serilog z oddzielnej klasy
            SerilogConfig.Configure();

            try {
                Log.Information("Uruchamianie aplikacji Warehouse Management System");
                RunApplication();
            } catch (Exception ex) {
                Log.Fatal(ex, "Krytyczny błąd aplikacji");
                System.Console.WriteLine($"Krytyczny błąd aplikacji: {ex.Message}");
                System.Console.WriteLine("Naciśnij dowolny klawisz, aby zakończyć...");
                System.Console.ReadKey();
            } finally {
                Log.CloseAndFlush();
            }
        }

        static void RunApplication() {
            Log.Information("Inicjalizacja aplikacji...");

            // Tworzenie bazy danych w pamięci
            var db = new MemoryDbContext();

            // --- repozytoria + UoW ---
            Log.Debug("Tworzenie repozytoriów...");
            IWarehouseRepository warehouseRepo = new WarehouseRepositoryMemory(db);
            IProductRepository productRepo = new ProductRepositoryMemory(db);
            ICustomerRepository customerRepo = new CustomerRepositoryMemory(db);
            IEmployeeRepository employeeRepo = new EmployeeRepositoryMemory(db);
            IUserRepository userRepo = new UserRepositoryMemory(db);
            IStockLevelRepository stockLevelRepo = new StockLevelRepositoryMemory(db);
            IOrderRepository orderRepo = new OrderRepositoryMemory(db);
            IOrderItemRepository orderItemRepo = new OrderItemRepositoryMemory(db);
            IPickingListRepository pickingListRepo = new PickingListRepositoryMemory(db);
            IAuditLogRepository auditLogRepo = new AuditLogRepositoryMemory(db);
            IUserContext userContext = new UserContext();
            IAuditLogService auditLogService = new AuditLogService(auditLogRepo, userRepo, new UnitOfWorkMemory(db));

            IUnitOfWork uow = new UnitOfWorkMemory(db);

            // --- serwisy ---
            Log.Debug("Tworzenie serwisów...");
            IWarehouseService warehouseSvc = new WarehouseService(warehouseRepo, uow);
            IProductService productSvc = new ProductService(productRepo, uow);
            ICustomerService customerSvc = new CustomerService(customerRepo, uow);
            IEmployeeService employeeSvc = new EmployeeService(employeeRepo, userRepo, warehouseRepo, uow);
            IStockLevelService stockLevelSvc = new StockLevelService(stockLevelRepo, warehouseRepo, productRepo, uow);
            IOrderService orderSvc = new OrderService(orderRepo, customerRepo, productRepo, orderItemRepo, uow,auditLogService,userContext,stockLevelSvc);
            IPickingListService pickingListSvc = new PickingListService(pickingListRepo, orderRepo, employeeRepo, uow);
            IAuditLogService auditLogSvc = new AuditLogService(auditLogRepo, userRepo, uow);
            IUserService userService = new UserService(userRepo, uow);

            // --- SEED danych startowych ---
            Log.Information("Rozpoczynanie seedowania danych...");
            DataSeeder seeder = new DataSeeder(
                warehouseSvc,
                productSvc,
                customerSvc,
                employeeSvc,
                orderSvc,
                pickingListSvc,
                stockLevelSvc,
                auditLogSvc,userService);

            var seedResult = seeder.Seed();
            Log.Information("Seedowanie danych zakończone pomyślnie");

            System.Console.Clear();
            System.Console.WriteLine(">>> Dane zaseedowane pomyślnie. Dostępne:");
            System.Console.WriteLine($"   - {db.Warehouses.Count} magazynów");
            System.Console.WriteLine($"   - {db.Products.Count} produktów");
            System.Console.WriteLine($"   - {db.Customers.Count} klientów");
            System.Console.WriteLine($"   - {db.Employees.Count} pracowników");
            System.Console.WriteLine($"   - {db.Orders.Count} zamówień");
            System.Console.WriteLine($"   - {db.PickingLists.Count} list kompletacyjnych");
            System.Console.WriteLine($"   - {db.AuditLogs.Count} logów audytowych");
            System.Console.WriteLine("\nNaciśnij dowolny klawisz, aby kontynuować...");
            System.Console.ReadKey(true);

            Log.Information("Uruchamianie głównego menu...");
            var mainMenu = new ProjectApp.Console.UI.MainMenu(
                warehouseSvc,
                productSvc,
                customerSvc,
                employeeSvc,
                orderSvc,
                auditLogSvc);

            mainMenu.Run();

            Log.Information("Aplikacja zakończona");
        }
    }
}
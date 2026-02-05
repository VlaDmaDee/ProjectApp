using ProjectApp.Console.Helpers;
using ProjectApp.ServiceAbstractions;
using ProjectApp.Services;
using Serilog;

namespace ProjectApp.Console.UI {
    public class MainMenu {
        private readonly WarehouseMenu _warehouseMenu;
        private readonly ProductMenu _productMenu;
        private readonly CustomerMenu _customerMenu;
        private readonly EmployeeMenu _employeeMenu;
        private readonly OrderMenu _orderMenu;
        private readonly AuditLogMenu _auditLogMenu;
        private readonly ILogger _logger;

        public MainMenu(
            IWarehouseService warehouseSvc,
            IProductService productSvc,
            ICustomerService customerSvc,
            IEmployeeService employeeSvc,
            IOrderService orderSvc,
            IAuditLogService auditLogSvc) {
            _logger = Log.ForContext<MainMenu>();
            _warehouseMenu = new WarehouseMenu(warehouseSvc);
            _productMenu = new ProductMenu(productSvc);
            _customerMenu = new CustomerMenu(customerSvc);
            _employeeMenu = new EmployeeMenu(employeeSvc, warehouseSvc);
            _orderMenu = new OrderMenu(orderSvc, customerSvc, productSvc);
            _auditLogMenu = new AuditLogMenu(auditLogSvc);

            _logger.Debug("MainMenu zainicjalizowany");
        }

        public void Run() {
            _logger.Information("Uruchomiono główne menu");

            while (true) {
                System.Console.Clear();
                System.Console.WriteLine("===============================");
                System.Console.WriteLine("APLIKACJA DO ZARZĄDZANIA MAGAZYNEM");
                System.Console.WriteLine("===============================");
                System.Console.WriteLine("1) Magazyny");
                System.Console.WriteLine("2) Produkty");
                System.Console.WriteLine("3) Klienci");
                System.Console.WriteLine("4) Pracownicy");
                System.Console.WriteLine("5) Zamówienia");
                System.Console.WriteLine("6) Logi audytowe");
                System.Console.WriteLine("0) Wyjście");
                System.Console.Write("Wybierz opcję: ");
                var key = System.Console.ReadKey();
                System.Console.WriteLine();

                switch (key.KeyChar) {
                    case '1':
                        _logger.Information("Wybrano opcję: Magazyny");
                        _warehouseMenu.Run();
                        break;
                    case '2':
                        _logger.Information("Wybrano opcję: Produkty");
                        _productMenu.Run();
                        break;
                    case '3':
                        _logger.Information("Wybrano opcję: Klienci");
                        _customerMenu.Run();
                        break;
                    case '4':
                        _logger.Information("Wybrano opcję: Pracownicy");
                        _employeeMenu.Run();
                        break;
                    case '5':
                        _logger.Information("Wybrano opcję: Zamówienia");
                        _orderMenu.Run();
                        break;
                    case '6':
                        _logger.Information("Wybrano opcję: Logi audytowe");
                        _auditLogMenu.Run();
                        break;
                    case '0':
                        _logger.Information("Wyjście z aplikacji");
                        return;
                    default:
                        _logger.Warning("Wybrano nieznaną opcję: {Option}", key.KeyChar);
                        System.Console.WriteLine("Nieznana opcja.");
                        ConsoleHelpers.Pause();
                        break;
                }
            }
        }
    }
}
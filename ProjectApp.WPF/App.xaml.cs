using System.Windows;
using ProjectApp.Abstractions;
using ProjectApp.DataAccess.Memory;
using ProjectApp.DataAccess.Memory.Repositories;
using ProjectApp.ServiceAbstractions;
using ProjectApp.Services;
using ProjectApp.WPF.Core;
using ProjectApp.WPF.ViewModels;
using ProjectApp.WPF.Views;

namespace ProjectApp.WPF {
    public partial class App : Application {
        private IWindowService _windowService;
        private MainViewModel _mainVM;
        private MainWindow _mainWindow;

        public App() {
            DispatcherUnhandledException += App_DispatcherUnhandledException;
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e) {
            MessageBox.Show($"Wystąpił krytyczny błąd: {e.Exception.Message}\n\n{e.Exception.StackTrace}",
                            "Błąd Aplikacji", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }

        protected override void OnStartup(StartupEventArgs e) {
            this.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            base.OnStartup(e);

            try {
                // --- INICJALIZACJA BAZY I REPOZYTORIÓW ---
                var db = new MemoryDbContext();
                IUnitOfWork uow = new UnitOfWorkMemory(db);

                var warehouseRepo = new WarehouseRepositoryMemory(db);
                var productRepo = new ProductRepositoryMemory(db);
                var customerRepo = new CustomerRepositoryMemory(db);
                var employeeRepo = new EmployeeRepositoryMemory(db);
                var userRepo = new UserRepositoryMemory(db);
                var orderRepo = new OrderRepositoryMemory(db);
                var orderItemRepo = new OrderItemRepositoryMemory(db);
                var stockLevelRepo = new StockLevelRepositoryMemory(db);
                var pickingListRepo = new PickingListRepositoryMemory(db);
                var auditLogRepo = new AuditLogRepositoryMemory(db);

                IUserContext userContext = new UserContext();
                IAuditLogService auditLogService = new AuditLogService(auditLogRepo, userRepo, uow);

                // --- TWORZENIE SERWISÓW POMOCNICZYCH ---
                var warehouseService = new WarehouseService(warehouseRepo, uow);
                var productService = new ProductService(productRepo, uow);
                var customerService = new CustomerService(customerRepo, uow);
                var userService = new UserService(userRepo, uow);
                var employeeService = new EmployeeService(employeeRepo, userRepo, warehouseRepo, uow);
                var pickingListService = new PickingListService(pickingListRepo, orderRepo, employeeRepo, uow);

                
                var stockLevelService = new StockLevelService(stockLevelRepo, warehouseRepo, productRepo, uow);

              
                IOrderService orderService = new OrderService(
                    orderRepo,
                    customerRepo,
                    productRepo,
                    orderItemRepo,
                    uow,
                    auditLogService,
                    userContext,
                    stockLevelService 
                );

                // --- SEEDER ---
                var seeder = new DataSeeder(warehouseService, productService, customerService, employeeService, orderService, pickingListService, stockLevelService, auditLogService, userService);
                seeder.Seed();

                _windowService = new WpfWindowService();

                // --- LOGIKA LOGOWANIA ---
                var loginVM = new LoginViewModel(userService, userContext);
                var loginWindow = new LoginWindow { DataContext = loginVM };

                loginVM.OnLoginSuccess += () => {
                    OpenMainWindow(
                        warehouseService, productService, customerService, employeeService,
                        orderService, stockLevelService, userService, pickingListService,
                        auditLogService, userContext
                    );
                    loginWindow.Close();
                };

                loginVM.OnCloseRequest += () => {
                    loginWindow.Close();
                    Shutdown();
                };

                loginWindow.Show();
            } catch (Exception ex) {
                MessageBox.Show($"Błąd podczas uruchamiania: {ex.Message}");
                Shutdown();
            }
        }

        private void OpenMainWindow(
            IWarehouseService wh, IProductService pr, ICustomerService cu, IEmployeeService em,
            IOrderService ord, IStockLevelService sl, IUserService us, IPickingListService pl,
            IAuditLogService al, IUserContext ctx) {
            try {
                var whListVM = new WarehouseListViewModel(wh, _windowService);
                var prodListVM = new ProductListViewModel(pr, _windowService);
                var custListVM = new CustomerListViewModel(cu, _windowService);
                var empListVM = new EmployeeListViewModel(em, wh, _windowService);
                var ordListVM = new OrderListViewModel(ord, cu, pr, _windowService);
                var stockListVM = new StockLevelListViewModel(sl, wh, pr, _windowService);
                var userListVM = new UserListViewModel(us, _windowService);
                var pickListVM = new PickingListViewModel(pl, ord, em, _windowService);
                var auditVM = new AuditLogListViewModel(al, _windowService);

                _mainVM = new MainViewModel(
                    whListVM, prodListVM, custListVM, empListVM, ordListVM,
                    pickListVM, userListVM, stockListVM, auditVM,
                    ctx
                );

                _mainWindow = new MainWindow { DataContext = _mainVM };

                this.MainWindow = _mainWindow;
                _mainWindow.Show();

                this.ShutdownMode = ShutdownMode.OnMainWindowClose;
            } catch (Exception ex) {
                MessageBox.Show($"Błąd podczas tworzenia Głównego Okna: {ex.Message}\n{ex.StackTrace}");
            }
        }
    }
}
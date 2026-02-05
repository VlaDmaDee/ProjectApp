using System.Windows; // Do Visibility (jeśli chcesz zwracać Visibility bezpośrednio)
using ProjectApp.DataModel.Enums; // Do RoleEnum
using ProjectApp.ServiceAbstractions; // Do IUserContext
using ProjectApp.WPF.Core;

namespace ProjectApp.WPF.ViewModels {
    public class MainViewModel : ViewModelBase {
        private readonly IUserContext _userContext;

        public string Title { get; private set; }

        // Istniejące ViewModele...
        public WarehouseListViewModel WarehousesVM { get; }
        public ProductListViewModel ProductsVM { get; }
        public CustomerListViewModel CustomersVM { get; }
        public EmployeeListViewModel EmployeesVM { get; }
        public OrderListViewModel OrdersVM { get; }
        public PickingListViewModel PickingListsVM { get; }
        public UserListViewModel UsersVM { get; }
        public StockLevelListViewModel StockLevelsVM { get; }
        public AuditLogListViewModel AuditLogsVM { get; }

        // --- NOWE WŁAŚCIWOŚCI UPRAWNIEŃ ---

        // Czy może zarządzać użytkownikami? (Tylko Admin)
        public bool CanManageUsers => _userContext.CurrentUser?.Role == RoleEnum.Admin;

        // Czy może widzieć logi? (Tylko Admin)
        public bool CanViewLogs => _userContext.CurrentUser?.Role == RoleEnum.Admin;

        // Czy może zarządzać pracownikami? (Admin i Manager)
        public bool CanManageEmployees => _userContext.CurrentUser?.Role == RoleEnum.Admin ||
                                          _userContext.CurrentUser?.Role == RoleEnum.Manager;

        // Konstruktor
        public MainViewModel(
            WarehouseListViewModel wh,
            ProductListViewModel pr,
            CustomerListViewModel cu,
            EmployeeListViewModel em,
            OrderListViewModel ord,
            PickingListViewModel pick,
            UserListViewModel usr,
            StockLevelListViewModel stk,
            AuditLogListViewModel aud,
            IUserContext userContext) // <--- Dodajemy Context
        {
            WarehousesVM = wh;
            ProductsVM = pr;
            CustomersVM = cu;
            EmployeesVM = em;
            OrdersVM = ord;
            PickingListsVM = pick;
            UsersVM = usr;
            StockLevelsVM = stk;
            AuditLogsVM = aud;
            _userContext = userContext;

            // Ustawiamy tytuł z nazwą użytkownika
            var login = _userContext.CurrentUser?.Login ?? "Nieznany";
            var role = _userContext.CurrentUser?.Role.ToString() ?? "Brak";
            Title = $"System do Zarzadzania Magazynami: {login} ({role})";
        }
    }
}
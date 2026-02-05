using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ProjectApp.WPF.ViewModels {
    public class EmployeeEditorViewModel : ViewModelBase {
        private readonly IEmployeeService _employeeService;
        private readonly IWarehouseService _warehouseService; // Potrzebny do listy magazynów
        private readonly IWindowService _windowService;
        private readonly Guid? _editingId;

        private string _login = "";
        private string _firstName = "";
        private string _lastName = "";
        private string _position = "";
        private string _email = "";
        private DateTime _hireDate = DateTime.Now;
        private Warehouse? _selectedWarehouse;

        public string Title => _editingId.HasValue ? "Edytuj Pracownika" : "Dodaj Pracownika";

        // Pola formularza
        public string Login { get => _login; set => SetProperty(ref _login, value); }
        public string FirstName { get => _firstName; set => SetProperty(ref _firstName, value); }
        public string LastName { get => _lastName; set => SetProperty(ref _lastName, value); }
        public string Position { get => _position; set => SetProperty(ref _position, value); }
        public string Email { get => _email; set => SetProperty(ref _email, value); }
        public DateTime HireDate { get => _hireDate; set => SetProperty(ref _hireDate, value); }

        // Lista magazynów do ComboBoxa
        public ObservableCollection<Warehouse> AvailableWarehouses { get; } = new();

        // Wybrany magazyn w ComboBoxie
        public Warehouse? SelectedWarehouse {
            get => _selectedWarehouse;
            set => SetProperty(ref _selectedWarehouse, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public event Action<bool>? RequestClose;

        public EmployeeEditorViewModel(
            IEmployeeService employeeService,
            IWarehouseService warehouseService,
            IWindowService windowService,
            Employee? employee = null) {
            _employeeService = employeeService;
            _warehouseService = warehouseService;
            _windowService = windowService;

            // 1. Załaduj listę magazynów
            foreach (var w in _warehouseService.GetAll()) AvailableWarehouses.Add(w);

            if (employee != null) {
                _editingId = employee.Id;
                Login = employee.Login;
                FirstName = employee.FirstName;
                LastName = employee.LastName;
                Position = employee.Position;
                Email = employee.Email;
                HireDate = employee.HireDate;

                // Ustawienie wybranego magazynu (porównanie po ID, bo obiekty mogą być różne instancjami)
                if (employee.Warehouse != null) {
                    SelectedWarehouse = AvailableWarehouses.FirstOrDefault(w => w.Id == employee.Warehouse.Id);
                }
            }

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => RequestClose?.Invoke(false));
        }

        private void Save() {
            try {
                if (_editingId.HasValue) {
                    _employeeService.UpdatePosition(_editingId.Value, Position);

                    if (SelectedWarehouse != null)
                        _employeeService.AssignToWarehouse(_editingId.Value, SelectedWarehouse.Id);
                    else
                        _employeeService.RemoveFromWarehouse(_editingId.Value);
                } else {
                    // Przy tworzeniu wymagane hasło (dummy hash dla przykładu)
                    _employeeService.CreateEmployee(Login, "defaultHash", Email, FirstName, LastName, HireDate, Position, SelectedWarehouse?.Id);
                }
                RequestClose?.Invoke(true);
            } catch (Exception ex) {
                _windowService.ShowError(ex.Message);
            }
        }
    }
}
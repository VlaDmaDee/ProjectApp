using System.Collections.ObjectModel;
using System.Windows.Input;
using ProjectApp.DataModel;
using ProjectApp.DataModel.Enums; // Namespace dla OrderStatus
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;

namespace ProjectApp.WPF.ViewModels {
    public class PickingListEditorViewModel : ViewModelBase {
        private readonly IPickingListService _pickingService;
        private readonly IWindowService _windowService;

        public ObservableCollection<Order> Orders { get; } = new();
        public ObservableCollection<Employee> Employees { get; } = new();

        public string Title => "Nowa Lista Kompletacyjna";

        private Order? _selectedOrder;
        public Order? SelectedOrder {
            get => _selectedOrder;
            set => SetProperty(ref _selectedOrder, value);
        }

        private Employee? _selectedEmployee;
        public Employee? SelectedEmployee {
            get => _selectedEmployee;
            set => SetProperty(ref _selectedEmployee, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public event Action<bool>? RequestClose;

        public PickingListEditorViewModel(
            IPickingListService pickingService,
            IOrderService orderService,
            IEmployeeService employeeService,
            IWindowService windowService) {
            _pickingService = pickingService;
            _windowService = windowService;

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => Close(false));

            LoadLists(orderService, employeeService);
        }

        private void LoadLists(IOrderService orderService, IEmployeeService employeeService) {
            // 1. Pracownicy (Aktywni)
            foreach (var emp in employeeService.GetAll()) Employees.Add(emp);

            // 2. Zamówienia
            // Zgodnie z Twoim serwisem PickingListService:
            // "if (order.Status != OrderStatus.Processing) throw..."
            // "if (pickingLists.Any(...)) throw..."

            var existingPickingLists = _pickingService.GetAll();
            var orderIdsWithPickingList = existingPickingLists.Select(pl => pl.Order.Id).ToHashSet();

            var validOrders = orderService.GetAll()
                .Where(o => o.Status == OrderStatus.Processing) // TYLKO PROCESSING
                .Where(o => !orderIdsWithPickingList.Contains(o.Id)) // TYLKO TE BEZ LISTY
                .ToList();

            foreach (var ord in validOrders) Orders.Add(ord);

            if (Orders.Count == 0) {
                // Opcjonalnie: informacja dla usera
                // _windowService.ShowMessage("Brak zamówień o statusie 'Processing' gotowych do kompletacji.", "Info");
            }
        }

        private void Save() {
            if (SelectedOrder == null || SelectedEmployee == null) {
                _windowService.ShowError("Wybierz zamówienie i pracownika.");
                return;
            }

            try {
                _pickingService.CreatePickingList(SelectedOrder.Id, SelectedEmployee.Id);
                Close(true);
            } catch (Exception ex) {
                _windowService.ShowError($"Błąd zapisu: {ex.Message}");
            }
        }

        private void Close(bool result) => RequestClose?.Invoke(result);
    }
}
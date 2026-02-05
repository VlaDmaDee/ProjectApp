using System.Collections.ObjectModel;
using System.Windows.Input;
using ProjectApp.DataModel;
using ProjectApp.DataModel.Enums;
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;

namespace ProjectApp.WPF.ViewModels {
    public class OrderEditorViewModel : ViewModelBase {
        private readonly IOrderService _orderService;
        private readonly IWindowService _windowService;
        private readonly Order? _editingOrder; // Jeśli null -> tryb dodawania

        public string Title => _editingOrder == null ? "Nowe Zamówienie" : "Edycja Zamówienia";
        public bool IsNew => _editingOrder == null;

        // Dane do ComboBoxów
        public ObservableCollection<Customer> Customers { get; } = new();
        public ObservableCollection<OrderStatus> Statuses { get; } = new();

        // Pola formularza
        private Customer? _selectedCustomer;
        public Customer? SelectedCustomer {
            get => _selectedCustomer;
            set => SetProperty(ref _selectedCustomer, value);
        }

        private string _shippingAddress = "";
        public string ShippingAddress {
            get => _shippingAddress;
            set => SetProperty(ref _shippingAddress, value);
        }

        private OrderStatus _status;
        public OrderStatus Status {
            get => _status;
            set => SetProperty(ref _status, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public event Action<bool>? RequestClose;

        // Konstruktor (dla Add/Edit)
        public OrderEditorViewModel(IOrderService orderService, ICustomerService customerService, IWindowService windowService, Order? order = null) {
            _orderService = orderService;
            _windowService = windowService;
            _editingOrder = order;

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => Close(false));

            LoadData(customerService);
        }

        private void LoadData(ICustomerService customerService) {
            // Klienci
            foreach (var c in customerService.GetAll()) Customers.Add(c);

            // Statusy (enum)
            foreach (var s in Enum.GetValues(typeof(OrderStatus)).Cast<OrderStatus>()) {
                Statuses.Add(s);
            }

            if (_editingOrder != null) {
                // Tryb Edycji
                // Wybieramy klienta z listy na podstawie ID
                SelectedCustomer = Customers.FirstOrDefault(c => c.Id == _editingOrder.Customer.Id);
                ShippingAddress = _editingOrder.ShippingAddress;
                Status = _editingOrder.Status;
            } else {
                // Tryb Dodawania
                Status = OrderStatus.New;
            }
        }

        private void Save() {
            if (SelectedCustomer == null) {
                _windowService.ShowError("Wybierz klienta.");
                return;
            }
            if (string.IsNullOrWhiteSpace(ShippingAddress)) {
                _windowService.ShowError("Wpisz adres.");
                return;
            }

            try {
                if (IsNew) {
                    // Tworzenie nowego (zawsze status New wg serwisu)
                    _orderService.CreateOrder(SelectedCustomer.Id, ShippingAddress);
                } else {
                    // Edycja
                    // 1. Aktualizacja statusu
                    if (_editingOrder!.Status != Status) {
                        _orderService.UpdateStatus(_editingOrder.Id, Status);
                    }
                    // 2. Aktualizacja adresu (Service nie ma UpdateAddress w OrderService.cs który podałeś?)
                    // Twoja klasa OrderService nie ma metody UpdateAddress. 
                    // Jeśli chcesz edytować adres, musisz dodać taką metodę w serwisie.
                    // Zakładam, że na razie edytujemy tylko status.
                }

                Close(true);
            } catch (Exception ex) {
                _windowService.ShowError($"Błąd zapisu: {ex.Message}");
            }
        }

        private void Close(bool result) => RequestClose?.Invoke(result);
    }
}
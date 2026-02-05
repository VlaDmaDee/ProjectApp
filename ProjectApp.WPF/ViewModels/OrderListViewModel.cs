using System.Collections.ObjectModel;
using System.Windows.Input;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;

namespace ProjectApp.WPF.ViewModels {
    public class OrderListViewModel : ViewModelBase {
        private readonly IOrderService _orderService;
        private readonly ICustomerService _customerService;
        private readonly IProductService _productService;
        private readonly IWindowService _windowService;
        private Order? _selectedOrder;

        public ObservableCollection<Order> Orders { get; } = new();

        public Order? SelectedOrder {
            get => _selectedOrder;
            set {
                SetProperty(ref _selectedOrder, value);
                (EditCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (ManageItemsCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ManageItemsCommand { get; }
        public ICommand RefreshCommand { get; }

        public OrderListViewModel(IOrderService orderService, ICustomerService customerService, IProductService productService, IWindowService windowService) {
            _orderService = orderService;
            _customerService = customerService;
            _productService = productService;
            _windowService = windowService;

            AddCommand = new RelayCommand(_ => Add());
            EditCommand = new RelayCommand(_ => Edit(), _ => SelectedOrder != null);
            DeleteCommand = new RelayCommand(_ => Delete(), _ => SelectedOrder != null);
            ManageItemsCommand = new RelayCommand(_ => ManageItems(), _ => SelectedOrder != null);
            RefreshCommand = new RelayCommand(_ => LoadData());

            LoadData();
        }

        private void LoadData() {
            Orders.Clear();
            foreach (var item in _orderService.GetAll()) Orders.Add(item);
        }

        private void Add() {
            var vm = new OrderEditorViewModel(_orderService, _customerService, _windowService);
            if (_windowService.ShowDialog(vm)) LoadData();
        }

        private void Edit() {
            if (SelectedOrder == null) return;
            // Przekazujemy SelectedOrder do edycji (np. zmiana statusu na Processing)
            var vm = new OrderEditorViewModel(_orderService, _customerService, _windowService, SelectedOrder);
            if (_windowService.ShowDialog(vm)) LoadData();
        }

        private void ManageItems() {
            if (SelectedOrder == null) return;
            var vm = new OrderItemsViewModel(_orderService, _productService, _windowService, SelectedOrder);
            _windowService.ShowDialog(vm);
            LoadData(); // Odświeżamy listę, bo TotalValue mogło się zmienić
        }

        private void Delete() {
            if (SelectedOrder == null) return;
            try {
                _orderService.Delete(SelectedOrder.Id);
                LoadData();
            } catch (Exception ex) {
                _windowService.ShowError(ex.Message);
            }
        }
    }
}
using System.Collections.ObjectModel;
using System.Windows.Input;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;

namespace ProjectApp.WPF.ViewModels {
    public class OrderItemsViewModel : ViewModelBase {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly IWindowService _windowService;
        private readonly Order _order; // Edytowane zamówienie

        public ObservableCollection<OrderItem> Items { get; } = new();
        public ObservableCollection<Product> AvailableProducts { get; } = new();

        private Product? _selectedProductToAdd;
        public Product? SelectedProductToAdd {
            get => _selectedProductToAdd;
            set {
                SetProperty(ref _selectedProductToAdd, value);
                // Sugerujemy cenę? Twoja klasa Product nie ma pola Price, 
                // więc user musi wpisać cenę ręcznie, lub musisz dodać Price do Product.
                // Zakładam, że wpisujemy ręcznie, więc resetuję cenę lub ustawiam domyślną.
                if (value != null) {
                    // PriceToAdd = 100; // Domyślna wartość, jeśli chcesz
                }
            }
        }

        private int _quantityToAdd = 1;
        public int QuantityToAdd {
            get => _quantityToAdd;
            set => SetProperty(ref _quantityToAdd, value);
        }

        private decimal _priceToAdd;
        public decimal PriceToAdd {
            get => _priceToAdd;
            set => SetProperty(ref _priceToAdd, value);
        }

        public string OrderTitle => $"Pozycje zamówienia #{_order.Id.ToString()[..8]}... ({_order.Status})";

        public ICommand AddItemCommand { get; }

        public OrderItemsViewModel(IOrderService orderService, IProductService productService, IWindowService windowService, Order order) {
            _orderService = orderService;
            _productService = productService;
            _windowService = windowService;
            _order = order;

            AddItemCommand = new RelayCommand(_ => AddItem(), _ => CanAddItem());

            LoadData();
        }

        private void LoadData() {
            // Ładowanie produktów
            AvailableProducts.Clear();
            foreach (var p in _productService.GetAll()) AvailableProducts.Add(p);

            // Ładowanie pozycji
            RefreshItemsList();
        }

        private void RefreshItemsList() {
            Items.Clear();
            // Pobieramy "świeże" zamówienie z bazy, aby mieć zaktualizowane OrderItems
            var freshOrder = _orderService.Get(_order.Id);

            // UWAGA: Używamy nazwy właściwości zgodnej z Twoim modelem Order.cs -> OrderItems
            if (freshOrder != null && freshOrder.OrderItems != null) {
                foreach (var item in freshOrder.OrderItems) {
                    Items.Add(item);
                }
            }
        }

        private bool CanAddItem() {
            // Można dodawać tylko do nowych zamówień (zgodnie z logiką serwisów)
            // Jeśli serwis pozwala też w innych statusach, usuń warunek statusu.
            return SelectedProductToAdd != null && QuantityToAdd > 0 && PriceToAdd > 0 && _order.Status == ProjectApp.DataModel.Enums.OrderStatus.New;
        }

        private void AddItem() {
            if (SelectedProductToAdd == null) return;

            try {
                // Wywołanie metody z OrderService z 4 parametrami
                _orderService.AddOrderItem(_order.Id, SelectedProductToAdd.Id, QuantityToAdd, PriceToAdd);

                RefreshItemsList();

                // Reset formularza
                QuantityToAdd = 1;
                SelectedProductToAdd = null;
                PriceToAdd = 0;
            } catch (Exception ex) {
                _windowService.ShowError($"Błąd dodawania pozycji: {ex.Message}");
            }
        }
    }
}
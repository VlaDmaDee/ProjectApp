using System.Collections.ObjectModel;
using System.Windows.Input;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;

namespace ProjectApp.WPF.ViewModels {
    public class StockLevelEditorViewModel : ViewModelBase {
        private readonly IStockLevelService _stockService;
        private readonly IWarehouseService _warehouseService;
        private readonly IProductService _productService;
        private readonly IWindowService _windowService;

        private Warehouse? _selectedWarehouse;
        private Product? _selectedProduct;
        private int _minStockLevel;
        private string _location = "";

        // --- NOWE POLE: ILOŚĆ POCZĄTKOWA ---
        private int _initialQuantity;

        public ObservableCollection<Warehouse> Warehouses { get; } = new();
        public ObservableCollection<Product> Products { get; } = new();

        public string Title => "Dodaj Stan Magazynowy";

        public Warehouse? SelectedWarehouse { get => _selectedWarehouse; set => SetProperty(ref _selectedWarehouse, value); }
        public Product? SelectedProduct { get => _selectedProduct; set => SetProperty(ref _selectedProduct, value); }
        public int MinStockLevel { get => _minStockLevel; set => SetProperty(ref _minStockLevel, value); }
        public string Location { get => _location; set => SetProperty(ref _location, value); }

        // Binding do widoku
        public int InitialQuantity { get => _initialQuantity; set => SetProperty(ref _initialQuantity, value); }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public event Action<bool>? RequestClose;

        public StockLevelEditorViewModel(IStockLevelService stockService, IWarehouseService warehouseService, IProductService productService, IWindowService windowService) {
            _stockService = stockService;
            _warehouseService = warehouseService;
            _productService = productService;
            _windowService = windowService;

            // Ładowanie list
            foreach (var w in warehouseService.GetAll()) Warehouses.Add(w);
            foreach (var p in productService.GetAll()) Products.Add(p);

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => RequestClose?.Invoke(false));
        }

        private void Save() {
            try {
                if (SelectedWarehouse == null || SelectedProduct == null) {
                    _windowService.ShowError("Wybierz magazyn i produkt.");
                    return;
                }

                // 1. Tworzymy definicję stanu (domyślnie tworzy z ilością 0)
                var newId = _stockService.CreateStockLevel(SelectedWarehouse.Id, SelectedProduct.Id, Location, MinStockLevel);

                // 2. Jeśli wpisano ilość początkową > 0, aktualizujemy stan fizyczny
                if (InitialQuantity > 0) {
                    _stockService.UpdateQuantity(newId, InitialQuantity);
                }

                RequestClose?.Invoke(true);
            } catch (Exception ex) {
                _windowService.ShowError(ex.Message);
            }
        }
    }
}
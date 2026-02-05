using System.Collections.ObjectModel;
using System.Windows.Input;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;

namespace ProjectApp.WPF.ViewModels {
    public class StockLevelListViewModel : ViewModelBase {
        private readonly IStockLevelService _stockService;
        private readonly IWarehouseService _warehouseService;
        private readonly IProductService _productService;
        private readonly IWindowService _windowService;
        private StockLevel? _selectedStock;

        public ObservableCollection<StockLevel> StockLevels { get; } = new();

        public StockLevel? SelectedStock {
            get => _selectedStock;
            set {
                SetProperty(ref _selectedStock, value);
                // W przypadku stanów magazynowych zazwyczaj tylko usuwamy lub dodajemy nowe
                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public StockLevelListViewModel(
            IStockLevelService stockService,
            IWarehouseService warehouseService,
            IProductService productService,
            IWindowService windowService) {
            _stockService = stockService;
            _warehouseService = warehouseService;
            _productService = productService;
            _windowService = windowService;

            AddCommand = new RelayCommand(_ => Add());
            DeleteCommand = new RelayCommand(_ => Delete(), _ => SelectedStock != null);
            RefreshCommand = new RelayCommand(_ => LoadData());

            LoadData();
        }

        private void LoadData() {
            StockLevels.Clear();
            var data = _stockService.GetAll();
            foreach (var item in data) {
                StockLevels.Add(item);
            }
        }

        private void Add() {
            // Otwieramy edytor (który w tym przypadku służy do tworzenia relacji Magazyn-Produkt)
            var vm = new StockLevelEditorViewModel(_stockService, _warehouseService, _productService, _windowService);
            if (_windowService.ShowDialog(vm)) {
                LoadData();
            }
        }

        private void Delete() {
            if (SelectedStock == null) return;

            try {
                _stockService.Delete(SelectedStock.Id);
                LoadData();
            } catch (Exception ex) {
                _windowService.ShowError($"Nie udało się usunąć stanu: {ex.Message}");
            }
        }
    }
}
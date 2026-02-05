using System.Collections.ObjectModel;
using System.Windows.Input;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;

namespace ProjectApp.WPF.ViewModels {
    public class ProductListViewModel : ViewModelBase {
        private readonly IProductService _productService;
        private readonly IWindowService _windowService;
        private Product? _selectedProduct;

        public ObservableCollection<Product> Products { get; } = new();

        public Product? SelectedProduct {
            get => _selectedProduct;
            set { SetProperty(ref _selectedProduct, value); (EditCommand as RelayCommand)?.RaiseCanExecuteChanged(); }
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public ProductListViewModel(IProductService productService, IWindowService windowService) {
            _productService = productService;
            _windowService = windowService;

            AddCommand = new RelayCommand(_ => Add());
            EditCommand = new RelayCommand(_ => Edit(), _ => SelectedProduct != null);
            DeleteCommand = new RelayCommand(_ => Delete(), _ => SelectedProduct != null);
            RefreshCommand = new RelayCommand(_ => LoadData());
            LoadData();
        }

        private void LoadData() {
            Products.Clear();
            foreach (var p in _productService.GetAll()) Products.Add(p);
        }

        private void Add() {
            var vm = new ProductEditorViewModel(_productService, _windowService);
            if (_windowService.ShowDialog(vm)) LoadData();
        }

        private void Edit() {
            if (SelectedProduct == null) return;
            var vm = new ProductEditorViewModel(_productService, _windowService, SelectedProduct);
            if (_windowService.ShowDialog(vm)) LoadData();
        }

        private void Delete() {
            if (SelectedProduct == null) return;
            try { _productService.Delete(SelectedProduct.Id); LoadData(); } catch (Exception ex) { _windowService.ShowError(ex.Message); }
        }
    }
}
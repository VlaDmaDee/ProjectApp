using System.Windows.Input;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;

namespace ProjectApp.WPF.ViewModels {
    public class ProductEditorViewModel : ViewModelBase {
        private readonly IProductService _productService;
        private readonly IWindowService _windowService;
        private readonly Guid? _editingId; // Przechowujemy ID edytowanego obiektu

        private string _name = "";
        private string _sku = "";
        private decimal _weight;
        private string _dimensions = "";

        public string Title => _editingId.HasValue ? "Edytuj Produkt" : "Dodaj Produkt";

        public string Name { get => _name; set => SetProperty(ref _name, value); }
        public string SKU { get => _sku; set => SetProperty(ref _sku, value); }
        public decimal Weight { get => _weight; set => SetProperty(ref _weight, value); }
        public string Dimensions { get => _dimensions; set => SetProperty(ref _dimensions, value); }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public event Action<bool>? RequestClose;

        public ProductEditorViewModel(IProductService productService, IWindowService windowService, Product? product = null) {
            _productService = productService;
            _windowService = windowService;

            if (product != null) {
                // Tryb EDYCJI: Wczytujemy dane
                _editingId = product.Id;
                Name = product.Name;
                SKU = product.SKU;
                Weight = product.Weight;
                Dimensions = product.Dimensions;
            }

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => RequestClose?.Invoke(false));
        }

        private void Save() {
            try {
                if (_editingId.HasValue) {
                    // --- POPRAWKA ---
                    // Używamy metody Update, która zapisuje WSZYSTKIE pola (w tym wagę i wymiary)
                    _productService.Update(_editingId.Value, Name, SKU, Weight, Dimensions);
                } else {
                    // Tryb DODAWANIA
                    _productService.Create(Name, SKU, Weight, Dimensions);
                }

                // Zamykamy okno z sukcesem (true)
                RequestClose?.Invoke(true);
            } catch (Exception ex) {
                _windowService.ShowError($"Błąd zapisu: {ex.Message}");
            }
        }
    }
}
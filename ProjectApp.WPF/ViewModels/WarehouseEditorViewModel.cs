using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;
using ProjectApp.DataModel;
using System.Windows.Input;

namespace ProjectApp.WPF.ViewModels {
    public class WarehouseEditorViewModel : ViewModelBase {
        private readonly IWarehouseService _warehouseService;
        private readonly IWindowService _windowService;
        private readonly Guid? _editingId;

        private string _name = "";
        private string _address = "";
        private decimal _totalCapacity;

        public string Title => _editingId.HasValue ? "Edytuj Magazyn" : "Dodaj Magazyn";

        public string Name {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Address {
            get => _address;
            set => SetProperty(ref _address, value);
        }

        public decimal TotalCapacity {
            get => _totalCapacity;
            set => SetProperty(ref _totalCapacity, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        // Event do zamknięcia okna
        public event Action<bool>? RequestClose;

        public WarehouseEditorViewModel(IWarehouseService warehouseService, IWindowService windowService, Warehouse? warehouse = null) {
            _warehouseService = warehouseService;
            _windowService = windowService;

            if (warehouse != null) {
                _editingId = warehouse.Id;
                Name = warehouse.Name;
                Address = warehouse.Address;
                TotalCapacity = warehouse.TotalCapacity;
            }

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => RequestClose?.Invoke(false));
        }

        private void Save() {
            try {
                if (_editingId.HasValue) {
                    // W twoim serwisie są osobne metody do aktualizacji różnych pól
                    _warehouseService.Rename(_editingId.Value, Name);
                    _warehouseService.UpdateAddress(_editingId.Value, Address);
                    // Uwaga: UpdateCapacity wymaga podania też UsedCapacity, w edytorze zakładamy że nie zmieniamy Used
                    var current = _warehouseService.Get(_editingId.Value);
                    if (current != null)
                        _warehouseService.UpdateCapacity(_editingId.Value, TotalCapacity, current.UsedCapacity);
                } else {
                    _warehouseService.Create(Name, Address, TotalCapacity);
                }

                RequestClose?.Invoke(true);
            } catch (Exception ex) {
                _windowService.ShowError($"Błąd zapisu: {ex.Message}");
            }
        }
    }
}
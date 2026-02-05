using System.Collections.ObjectModel;
using System.Windows.Input;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;

namespace ProjectApp.WPF.ViewModels {
    public class WarehouseListViewModel : ViewModelBase {
        private readonly IWarehouseService _warehouseService;
        private readonly IWindowService _windowService;
        private Warehouse? _selectedWarehouse;

        public ObservableCollection<Warehouse> Warehouses { get; } = new();

        public Warehouse? SelectedWarehouse {
            get => _selectedWarehouse;
            set {
                SetProperty(ref _selectedWarehouse, value);
                // Wymuszenie odświeżenia stanu przycisków
                (EditCommand as RelayCommand)?.RaiseCanExecuteChanged(); // Opcjonalne jeśli używasz CommandManager
            }
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public WarehouseListViewModel(IWarehouseService warehouseService, IWindowService windowService) {
            _warehouseService = warehouseService;
            _windowService = windowService;

            AddCommand = new RelayCommand(_ => Add());
            EditCommand = new RelayCommand(_ => Edit(), _ => SelectedWarehouse != null);
            DeleteCommand = new RelayCommand(_ => Delete(), _ => SelectedWarehouse != null);
            RefreshCommand = new RelayCommand(_ => LoadData());

            LoadData();
        }

        private void LoadData() {
            Warehouses.Clear();
            var data = _warehouseService.GetAll();
            foreach (var item in data) {
                Warehouses.Add(item);
            }
        }

        private void Add() {
            var editorVm = new WarehouseEditorViewModel(_warehouseService, _windowService);
            if (_windowService.ShowDialog(editorVm)) {
                LoadData();
            }
        }

        private void Edit() {
            if (SelectedWarehouse == null) return;
            var editorVm = new WarehouseEditorViewModel(_warehouseService, _windowService, SelectedWarehouse);
            if (_windowService.ShowDialog(editorVm)) {
                LoadData();
            }
        }

        private void Delete() {
            if (SelectedWarehouse == null) return;

            // Tutaj prosta deaktywacja zgodnie z logiką serwisu
            try {
                _warehouseService.Delete(SelectedWarehouse.Id);
                LoadData();
            } catch (Exception ex) {
                _windowService.ShowError(ex.Message);
            }
        }
    }
}
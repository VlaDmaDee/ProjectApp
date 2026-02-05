using System.Collections.ObjectModel;
using System.Windows.Input;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;

namespace ProjectApp.WPF.ViewModels {
    public class PickingListViewModel : ViewModelBase {
        private readonly IPickingListService _pickingService;
        private readonly IOrderService _orderService;
        private readonly IEmployeeService _employeeService;
        private readonly IWindowService _windowService;

        public ObservableCollection<PickingList> PickingLists { get; } = new();

        // --- TO JEST BRAKUJĄCA WŁAŚCIWOŚĆ ---
        private PickingList? _selectedItem;
        public PickingList? SelectedItem {
            get => _selectedItem;
            set {
                SetProperty(ref _selectedItem, value);
                // Odświeżamy przyciski, które zależą od zaznaczenia (np. Usuń)
                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }
        // ------------------------------------

        public ICommand RefreshCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public PickingListViewModel(
            IPickingListService pickingService,
            IOrderService orderService,
            IEmployeeService employeeService,
            IWindowService windowService) {
            _pickingService = pickingService;
            _orderService = orderService;
            _employeeService = employeeService;
            _windowService = windowService;

            RefreshCommand = new RelayCommand(_ => LoadData());
            AddCommand = new RelayCommand(_ => Add());

            // Komenda usuwania aktywna tylko, gdy coś zaznaczono (SelectedItem != null)
            DeleteCommand = new RelayCommand(_ => Delete(), _ => SelectedItem != null);

            LoadData();
        }

        private void LoadData() {
            PickingLists.Clear();
            foreach (var item in _pickingService.GetAll()) PickingLists.Add(item);
        }

        private void Add() {
            var vm = new PickingListEditorViewModel(_pickingService, _orderService, _employeeService, _windowService);
            if (_windowService.ShowDialog(vm)) LoadData();
        }

        private void Delete() {
            if (SelectedItem == null) return;
            try {
                _pickingService.Delete(SelectedItem.Id);
                LoadData();
            } catch (Exception ex) {
                _windowService.ShowError(ex.Message);
            }
        }
    }
}
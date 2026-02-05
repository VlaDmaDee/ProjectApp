using System.Collections.ObjectModel;
using System.Windows.Input;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;

namespace ProjectApp.WPF.ViewModels {
    public class UserListViewModel : ViewModelBase {
        private readonly IUserService _userService;
        private readonly IWindowService _windowService;
        private User? _selectedUser;

        public ObservableCollection<User> Users { get; } = new();

        public User? SelectedUser {
            get => _selectedUser;
            set {
                SetProperty(ref _selectedUser, value);
                (EditCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public UserListViewModel(IUserService userService, IWindowService windowService) {
            _userService = userService;
            _windowService = windowService;

            AddCommand = new RelayCommand(_ => Add());
            EditCommand = new RelayCommand(_ => Edit(), _ => SelectedUser != null);
            DeleteCommand = new RelayCommand(_ => Delete(), _ => SelectedUser != null);
            RefreshCommand = new RelayCommand(_ => LoadData());

            LoadData();
        }

        private void LoadData() {
            Users.Clear();
            var data = _userService.GetAll();
            foreach (var item in data) {
                Users.Add(item);
            }
        }

        private void Add() {
            var vm = new UserEditorViewModel(_userService, _windowService);
            if (_windowService.ShowDialog(vm)) {
                LoadData();
            }
        }

        private void Edit() {
            if (SelectedUser == null) return;

            var vm = new UserEditorViewModel(_userService, _windowService, SelectedUser);
            if (_windowService.ShowDialog(vm)) {
                LoadData();
            }
        }

        private void Delete() {
            if (SelectedUser == null) return;

            try {
                _userService.Delete(SelectedUser.Id);
                LoadData();
            } catch (Exception ex) {
                _windowService.ShowError($"Błąd podczas usuwania użytkownika: {ex.Message}");
            }
        }
    }
}
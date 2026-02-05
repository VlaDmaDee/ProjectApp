using ProjectApp.DataModel;
using ProjectApp.DataModel.Enums;
using ProjectApp.ServiceAbstractions;
using ProjectApp.WPF.Core;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ProjectApp.WPF.ViewModels {
    public class UserEditorViewModel : ViewModelBase {
        private readonly IUserService _userService;
        private readonly IWindowService _windowService;
        private readonly Guid? _editingId;

        private string _login = "";
        private string _email = "";
        private RoleEnum _role;

        public ObservableCollection<RoleEnum> Roles { get; } = new();

        public string Title => "Użytkownik";
        public string Login { get => _login; set => SetProperty(ref _login, value); }
        public string Email { get => _email; set => SetProperty(ref _email, value); }
        public RoleEnum Role { get => _role; set => SetProperty(ref _role, value); }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public event Action<bool>? RequestClose;

        public UserEditorViewModel(IUserService userService, IWindowService windowService, User? user = null) {
            _userService = userService;
            _windowService = windowService;

            foreach (var r in Enum.GetValues(typeof(RoleEnum))) Roles.Add((RoleEnum)r);

            if (user != null) {
                _editingId = user.Id;
                Login = user.Login;
                Email = user.Email;
                Role = user.Role;
            }

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => RequestClose?.Invoke(false));
        }

        private void Save() {
            try {
                if (_editingId.HasValue) {
                    _userService.UpdateEmail(_editingId.Value, Email);
                    _userService.UpdateRole(_editingId.Value, Role);
                } else {
                    _userService.Create(Login, "defaultPass", Email, "Imie", "Nazwisko", Role);
                }
                RequestClose?.Invoke(true);
            } catch (Exception ex) { _windowService.ShowError(ex.Message); }
        }
    }
}
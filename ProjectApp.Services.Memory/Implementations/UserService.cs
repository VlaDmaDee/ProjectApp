// ProjectApp.Services.Memory/UserService.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;
using ProjectApp.DataModel.Enums;
using ProjectApp.ServiceAbstractions;

namespace ProjectApp.Services {
    public class UserService : IUserService {
        private readonly IUserRepository _users;
        private readonly IUnitOfWork _uow;

        public UserService(IUserRepository users, IUnitOfWork uow) {
            _users = users;
            _uow = uow;
        }

        public Guid Create(string login, string passwordHash, string email, string firstName, string lastName, RoleEnum role) {
            if (string.IsNullOrWhiteSpace(login))
                throw new ArgumentException("Login jest wymagany.", nameof(login));

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Hash has³a jest wymagany.", nameof(passwordHash));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email jest wymagany.", nameof(email));

            // Sprawdzenie duplikatu loginu
            if (_users.Query().Any(u => u.Login.Equals(login.Trim(), StringComparison.OrdinalIgnoreCase) && u.IsActive))
                throw new InvalidOperationException("U¿ytkownik o takim loginie ju¿ istnieje.");

            // Sprawdzenie duplikatu email
            if (_users.Query().Any(u => u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase) && u.IsActive))
                throw new InvalidOperationException("U¿ytkownik z takim emailem ju¿ istnieje.");

            var user = new User {
                Login = login.Trim(),
                PasswordHash = passwordHash,
                Email = email.Trim(),
                FirstName = firstName?.Trim() ?? "",
                LastName = lastName?.Trim() ?? "",
                Role = role,
                IsActive = true
            };

            _users.Add(user);
            _uow.SaveChanges();
            return user.Id;
        }

        public User? Get(Guid id) => _users.Get(id);

        public IReadOnlyList<User> GetAll() => _users.Query()
            .Where(u => u.IsActive)
            .OrderBy(u => u.Login)
            .ToList();

        public IReadOnlyList<User> Search(string? loginFragment) {
            var q = _users.Query().Where(u => u.IsActive);

            if (!string.IsNullOrWhiteSpace(loginFragment)) {
                q = q.Where(u => u.Login.Contains(loginFragment, StringComparison.OrdinalIgnoreCase));
            }

            return q.OrderBy(u => u.Login).ToList();
        }

        public bool UpdateLogin(Guid id, string newLogin) {
            if (string.IsNullOrWhiteSpace(newLogin))
                return false;

            var user = _users.Get(id);
            if (user is null || !user.IsActive)
                return false;

            var trimmed = newLogin.Trim();

            // Sprawdzenie duplikatu
            if (_users.Query().Any(u => u.Id != id &&
                u.Login.Equals(trimmed, StringComparison.OrdinalIgnoreCase) &&
                u.IsActive))
                throw new InvalidOperationException("Inny aktywny u¿ytkownik ma ju¿ taki login.");

            user.Login = trimmed;
            _uow.SaveChanges();
            return true;
        }

        public bool UpdateEmail(Guid id, string newEmail) {
            if (string.IsNullOrWhiteSpace(newEmail))
                return false;

            var user = _users.Get(id);
            if (user is null || !user.IsActive)
                return false;

            var trimmed = newEmail.Trim();

            // Sprawdzenie duplikatu
            if (_users.Query().Any(u => u.Id != id &&
                u.Email.Equals(trimmed, StringComparison.OrdinalIgnoreCase) &&
                u.IsActive))
                throw new InvalidOperationException("Inny aktywny u¿ytkownik ma ju¿ taki email.");

            user.Email = trimmed;
            _uow.SaveChanges();
            return true;
        }

        public bool UpdateRole(Guid id, RoleEnum newRole) {
            var user = _users.Get(id);
            if (user is null || !user.IsActive)
                return false;

            user.Role = newRole;
            _uow.SaveChanges();
            return true;
        }

        public bool ToggleActive(Guid id) {
            var user = _users.Get(id);
            if (user is null)
                return false;

            user.IsActive = !user.IsActive;
            _uow.SaveChanges();
            return true;
        }

        public bool Delete(Guid id) {
            var user = _users.Get(id);
            if (user is null)
                return false;

            // Zamiast fizycznego usuniêcia, deaktywujemy
            user.IsActive = false;
            _uow.SaveChanges();
            return true;
        }

        public User? Authenticate(string login, string password) {
            // W prawdziwej aplikacji tutaj sprawdzamy hashowanie has³a (BCrypt/Argon2).
            // Dla uproszczenia (zgodnie z Twoim DataSeederem) porównujemy stringi.
            var user = _users.Query()
                .FirstOrDefault(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase)
                                     && u.IsActive);

            if (user == null) return null;

            // Proste sprawdzenie has³a (w produkcji u¿yj weryfikacji hasha!)
            if (user.PasswordHash == password) {
                return user;
            }

            return null;
        }
    }
}
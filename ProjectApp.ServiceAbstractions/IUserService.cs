// ProjectApp.ServiceAbstractions/IUserService.cs
using ProjectApp.DataModel;
using ProjectApp.DataModel.Enums;

namespace ProjectApp.ServiceAbstractions {
    public interface IUserService {
        Guid Create(string login, string passwordHash, string email, string firstName, string lastName, RoleEnum role);
        User? Get(Guid id);
        IReadOnlyList<User> GetAll();
        IReadOnlyList<User> Search(string? loginFragment);
        bool UpdateLogin(Guid id, string newLogin);
        bool UpdateEmail(Guid id, string newEmail);
        bool UpdateRole(Guid id, RoleEnum newRole);
        bool ToggleActive(Guid id);
        bool Delete(Guid id);

        User? Authenticate(string login, string password);
    }
}
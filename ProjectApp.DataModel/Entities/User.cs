// ProjectApp.DataModel/User.cs
using ProjectApp.DataModel.Enums;

namespace ProjectApp.DataModel {
    public class User {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Login { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public RoleEnum Role { get; set; }
        public bool IsActive { get; set; } = true;
        public string Email { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
    }
}
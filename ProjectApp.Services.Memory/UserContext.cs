using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;

namespace ProjectApp.Services {
    public class UserContext : IUserContext {
        public User? CurrentUser { get; set; }
        public bool IsLoggedIn => CurrentUser != null;
    }
}
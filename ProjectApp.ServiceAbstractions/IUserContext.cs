using ProjectApp.DataModel;

namespace ProjectApp.ServiceAbstractions {
    public interface IUserContext {
        User? CurrentUser { get; set; }
        bool IsLoggedIn { get; }
    }
}
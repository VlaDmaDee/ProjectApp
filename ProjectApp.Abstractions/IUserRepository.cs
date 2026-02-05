// ProjectApp.Abstractions/IUserRepository.cs
using ProjectApp.DataModel;

namespace ProjectApp.Abstractions {
    public interface IUserRepository {
        IQueryable<User> Query();
        User? Get(Guid id);
        void Add(User entity);
        void Remove(User entity);
    }
}
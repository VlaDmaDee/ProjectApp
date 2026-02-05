// ProjectApp.DataAccess.Memory/Repositories/UserRepositoryMemory.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;

namespace ProjectApp.DataAccess.Memory.Repositories {
    public class UserRepositoryMemory : RepositoryMemoryBase<User>, IUserRepository {
        protected override List<User> Entities => _db.Users;
        public UserRepositoryMemory(MemoryDbContext db) : base(db) { }
    }
}
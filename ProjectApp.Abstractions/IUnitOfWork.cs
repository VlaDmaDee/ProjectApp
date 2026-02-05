// ProjectApp.Abstractions/IUnitOfWork.cs
namespace ProjectApp.Abstractions {
    public interface IUnitOfWork {
        int SaveChanges();
    }
}
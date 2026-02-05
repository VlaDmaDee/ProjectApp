// ProjectApp.Abstractions/IAuditLogRepository.cs
using ProjectApp.DataModel;

namespace ProjectApp.Abstractions {
    public interface IAuditLogRepository {
        IQueryable<AuditLog> Query();
        AuditLog? Get(Guid id);
        void Add(AuditLog entity);
        void Remove(AuditLog entity);
    }
}
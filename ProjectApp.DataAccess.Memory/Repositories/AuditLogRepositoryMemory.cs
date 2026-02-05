// ProjectApp.DataAccess.Memory/Repositories/AuditLogRepositoryMemory.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;

namespace ProjectApp.DataAccess.Memory.Repositories {
    public class AuditLogRepositoryMemory : RepositoryMemoryBase<AuditLog>, IAuditLogRepository {
        protected override List<AuditLog> Entities => _db.AuditLogs;
        public AuditLogRepositoryMemory(MemoryDbContext db) : base(db) { }
    }
}
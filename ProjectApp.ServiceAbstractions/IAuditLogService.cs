
using ProjectApp.DataModel;

namespace ProjectApp.Services {
    public interface IAuditLogService {
        Guid Log(string action, string entityType, string details, User user, string ipAddress = "");
        AuditLog? Get(Guid id);
        IReadOnlyList<AuditLog> GetAll();
        IReadOnlyList<AuditLog> GetByUser(Guid userId);
        IReadOnlyList<AuditLog> GetByDateRange(DateTime from, DateTime to);
        IReadOnlyList<AuditLog> Search(string? action = null, string? entityType = null, DateTime? fromDate = null, DateTime? toDate = null);

        event Action? LogAdded;
    }
}
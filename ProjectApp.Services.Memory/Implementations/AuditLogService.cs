using ProjectApp.Abstractions;
using ProjectApp.DataModel;
using ProjectApp.ServiceAbstractions;

namespace ProjectApp.Services {
    public class AuditLogService : IAuditLogService {
        private readonly IAuditLogRepository _auditLogs;
        private readonly IUserRepository _users;
        private readonly IUnitOfWork _uow;

        // Zdarzenie potrzebne do odświeżania widoku WPF
        public event Action? LogAdded;

        public AuditLogService(IAuditLogRepository auditLogs, IUserRepository users, IUnitOfWork uow) {
            _auditLogs = auditLogs;
            _users = users;
            _uow = uow;
        }

        // Zmieniono 'User' na 'User?' aby obsłużyć sytuacje systemowe
        public Guid Log(string action, string entityType, string details, User? user, string ipAddress = "") {
            if (string.IsNullOrWhiteSpace(action))
                throw new ArgumentException("Akcja jest wymagana.", nameof(action));

            if (string.IsNullOrWhiteSpace(entityType))
                throw new ArgumentException("Typ encji jest wymagany.", nameof(entityType));

            // 1. Logika naprawcza: Jeśli user jest null (np. akcja z serwisu bez kontekstu), 
            // próbujemy znaleźć admina lub pierwszego dostępnego użytkownika.
            if (user == null) {
                user = _users.Query().FirstOrDefault(u => u.Login == "admin")
                       ?? _users.Query().FirstOrDefault();
            }

            // 2. Jeśli nadal brak usera (np. pusta baza przy starcie aplikacji), 
            // zwracamy pusty Guid, aby nie wywołać błędu bazy danych.
            if (user == null) {
                return Guid.Empty;
            }

            var auditLog = new AuditLog {
                Id = Guid.NewGuid(),
                Action = action.Trim(),
                EntityType = entityType.Trim(),
                Details = details?.Trim() ?? "",
                User = user,
                IpAddress = ipAddress?.Trim() ?? "localhost",
                Timestamp = DateTime.Now
            };

            _auditLogs.Add(auditLog);
            _uow.SaveChanges();

            // 3. KLUCZOWE: Powiadamiamy ViewModel, że dodano log -> tabela się odświeży
            LogAdded?.Invoke();

            return auditLog.Id;
        }

        public AuditLog? Get(Guid id) => _auditLogs.Get(id);

        public IReadOnlyList<AuditLog> GetAll() => _auditLogs.Query()
            .OrderByDescending(al => al.Timestamp)
            .ToList();

        public IReadOnlyList<AuditLog> GetByUser(Guid userId) => _auditLogs.Query()
            .Where(al => al.User.Id == userId)
            .OrderByDescending(al => al.Timestamp)
            .ToList();

        public IReadOnlyList<AuditLog> GetByDateRange(DateTime from, DateTime to) => _auditLogs.Query()
            .Where(al => al.Timestamp >= from && al.Timestamp <= to)
            .OrderByDescending(al => al.Timestamp)
            .ToList();

        public IReadOnlyList<AuditLog> Search(string? action = null, string? entityType = null,
                                              DateTime? fromDate = null, DateTime? toDate = null) {
            var query = _auditLogs.Query();

            if (!string.IsNullOrWhiteSpace(action))
                query = query.Where(al => al.Action.Contains(action, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(entityType))
                query = query.Where(al => al.EntityType.Contains(entityType, StringComparison.OrdinalIgnoreCase));

            if (fromDate.HasValue)
                query = query.Where(al => al.Timestamp >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(al => al.Timestamp <= toDate.Value);

            return query.OrderByDescending(al => al.Timestamp).ToList();
        }
    }
}
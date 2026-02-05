// ProjectApp.DataModel/AuditLog.cs
namespace ProjectApp.DataModel {
    public class AuditLog {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Action { get; set; } = "";
        public DateTime Timestamp { get; set; }
        public string Details { get; set; } = "";
        public string EntityType { get; set; } = "";
        public string IpAddress { get; set; } = "";

        public User User { get; set; } = default!;
    }
}
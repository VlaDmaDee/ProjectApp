// ProjectApp.ServiceAbstractions/IDataSeeder.cs
namespace ProjectApp.ServiceAbstractions {
    public interface IDataSeeder {
        SeedResult Seed();
    }

    public sealed class SeedResult {
        public Guid Warehouse1Id { get; init; }
        public Guid Warehouse2Id { get; init; }
        public Guid Product1Id { get; init; }
        public Guid Product2Id { get; init; }
        public Guid Product3Id { get; init; }
        public Guid Product4Id { get; init; }
        public Guid Customer1Id { get; init; }
        public Guid Customer2Id { get; init; }
        public Guid Employee1Id { get; init; }
        public Guid Employee2Id { get; init; }
        public Guid Order1Id { get; init; }
        public Guid PickingList1Id { get; init; }
        public List<Guid> AuditLogIds { get; init; } = new();
    }
}
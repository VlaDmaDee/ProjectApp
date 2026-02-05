// ProjectApp.DataAccess.Memory/Repositories/PickingListRepositoryMemory.cs
using ProjectApp.Abstractions;
using ProjectApp.DataModel;

namespace ProjectApp.DataAccess.Memory.Repositories {
    public class PickingListRepositoryMemory : RepositoryMemoryBase<PickingList>, IPickingListRepository {
        protected override List<PickingList> Entities => _db.PickingLists;
        public PickingListRepositoryMemory(MemoryDbContext db) : base(db) { }
    }
}
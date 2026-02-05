// ProjectApp.Abstractions/IPickingListRepository.cs
using ProjectApp.DataModel;

namespace ProjectApp.Abstractions {
    public interface IPickingListRepository {
        IQueryable<PickingList> Query();
        PickingList? Get(Guid id);
        void Add(PickingList entity);
        void Remove(PickingList entity);
    }
}
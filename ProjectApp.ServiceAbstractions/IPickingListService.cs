// ProjectApp.ServiceAbstractions/IPickingListService.cs
using ProjectApp.DataModel;
using ProjectApp.DataModel.Enums;

namespace ProjectApp.ServiceAbstractions {
    public interface IPickingListService {
        Guid CreatePickingList(Guid orderId, Guid employeeId);
        PickingList? Get(Guid id);
        IReadOnlyList<PickingList> GetAll();
        IReadOnlyList<PickingList> GetByEmployee(Guid employeeId);
        IReadOnlyList<PickingList> GetByStatus(PickingStatus status);
        bool UpdateStatus(Guid pickingListId, PickingStatus newStatus);
        bool Delete(Guid id);
    }
}
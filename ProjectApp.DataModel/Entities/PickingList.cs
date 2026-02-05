// ProjectApp.DataModel/PickingList.cs
using ProjectApp.DataModel.Enums;

namespace ProjectApp.DataModel {
    public class PickingList {
        public Guid Id { get; init; } = Guid.NewGuid();
        public DateTime CreationDate { get; set; }
        public PickingStatus Status { get; set; }

        public Order Order { get; set; } = default!;
        public Employee Employee { get; set; } = default!;
    }
}
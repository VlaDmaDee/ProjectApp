// ProjectApp.DataModel/Employee.cs
namespace ProjectApp.DataModel {
    public class Employee : User {
        public DateTime HireDate { get; set; }
        public string Position { get; set; } = "";
        public Warehouse? Warehouse { get; set; }
        public ICollection<PickingList> PickingLists { get; } = new List<PickingList>();
    }
}
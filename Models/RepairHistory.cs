namespace EquipmentService.Models
{
    public class RepairHistory
    {
        public int RepairHistoryId { get; set; }
        public string Notes { get; set; }
        public int DeviceId { get; set; }
        public Device Device { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
    }
}

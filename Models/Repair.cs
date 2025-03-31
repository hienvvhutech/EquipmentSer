using System.ComponentModel.DataAnnotations;

namespace EquipmentService.Models
{
    public class Repair
    {
        [Key]
        public int RepairId { get; set; }
        public DateTime RepairDate { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public decimal Cost { get; set; }
        public int DeviceId { get; set; }
        public Device Device { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
    }
}

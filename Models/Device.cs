using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EquipmentService.Models
{
    public class Device
    {
        [Key]
        public int DeviceId { get; set; }
        [Required(ErrorMessage = "Device Name is required")]
        public string DeviceName { get; set; }
        [Required(ErrorMessage = "Device Type is required")]
        public string DeviceType { get; set; }
        public string? Description { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal Value { get; set; }
        [Required(ErrorMessage = "Location is required")]
        public string Location { get; set; }
        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public ICollection<RepairHistory> RepairHistories { get; set; } // Thêm thuộc tính này
        public ICollection<Repair> Repairs { get; set; } // Thêm thuộc tính này
    }
}

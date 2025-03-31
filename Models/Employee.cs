using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EquipmentService.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public ICollection<RepairHistory> RepairHistories { get; set; } // Thêm thuộc tính này
        public ICollection<Repair> Repairs { get; set; } // Thêm thuộc tính này
    }
}

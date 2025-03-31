using EquipmentService.Models;
using System.ComponentModel.DataAnnotations;

namespace EquipmentService.Models
{
    public class Maintenance
    {
        [Key]
        public int MaintenanceId { get; set; }
        public int DeviceId { get; set; }
        public Device Device { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public string Frequency { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
    }
}

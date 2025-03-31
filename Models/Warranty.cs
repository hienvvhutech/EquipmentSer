using System.ComponentModel.DataAnnotations;

namespace EquipmentService.Models
{
    public class Warranty
    {
        [Key]
        public int WarrantyId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Terms { get; set; }
        public int DeviceId { get; set; }
        public Device Device { get; set; }
    }
}

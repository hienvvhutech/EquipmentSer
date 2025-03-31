using System.ComponentModel.DataAnnotations;

namespace EquipmentService.Models
{
    public class Inventory
    {
        [Key]
        public int InventoryId { get; set; }
        public int DeviceId { get; set; }
        public Device Device { get; set; }
        public DateTime InventoryDate { get; set; }
        public string Condition { get; set; }
    }
}

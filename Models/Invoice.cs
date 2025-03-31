using EquipmentService.Models;
using System.ComponentModel.DataAnnotations;

namespace EquipmentService.Models
{
    public class Invoice
    {
        [Key]
        public int InvoiceId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public int RepairId { get; set; }
        public Repair Repair { get; set; }
    }
}
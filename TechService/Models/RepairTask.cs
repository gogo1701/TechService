using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechService.Models
{
    public class RepairTask
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("RepairOrder")]
        public int RepairOrderId { get; set; }

        [MaxLength(100)]
        public string Description { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        public RepairOrder RepairOrder { get; set; }
    }
}

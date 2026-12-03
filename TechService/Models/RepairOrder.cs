using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechService.Models
{
    public class RepairOrder
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Device")]
        public int DeviceId { get; set; }

        [MaxLength(300)]
        public string ReportedProblem { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public RepairOrderStatus Status { get; set; } = RepairOrderStatus.Received;

        public Device Device { get; set; }

        public ICollection<RepairTask> RepairTasks { get; set; } = new List<RepairTask>();
    }
}

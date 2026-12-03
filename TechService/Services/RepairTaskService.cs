using TechService.Data;
using TechService.Models;

namespace TechService.Services
{
    public class RepairTaskService
    {
        private readonly TechServiceDbContext _context;

        public RepairTaskService(TechServiceDbContext context)
        {
            _context = context;
        }

        public RepairTask GetRepairTaskById(int id)
        {
            return _context.RepairTasks.FirstOrDefault(rt => rt.Id == id);
        }

        public ICollection<RepairTask> GetAllRepairTasks()
        {
            return _context.RepairTasks.ToList();
        }

        public ICollection<RepairTask> GetRepairTasksByRepairOrderId(int repairOrderId)
        {
            return _context.RepairTasks.Where(rt => rt.RepairOrderId == repairOrderId).ToList();
        }

        public RepairTask CreateRepairTask(RepairTask newRepairTask)
        {
            _context.RepairTasks.Add(newRepairTask);
            _context.SaveChanges();
            return newRepairTask;
        }

        public void AddBulkRepairTasks(ICollection<RepairTask> repairTasks)
        {
            _context.RepairTasks.AddRange(repairTasks);
            _context.SaveChanges();
        }
    }
}

using TechService.Data;
using TechService.Models;

namespace TechService.Services
{
    public class RepairOrderService
    {
        private readonly TechServiceDbContext _context;

        public RepairOrderService(TechServiceDbContext context)
        {
            _context = context;
        }

        public RepairOrder GetRepairOrderById(int id)
        {
            return _context.RepairOrders.FirstOrDefault(ro => ro.Id == id);
        }

        public ICollection<RepairOrder> GetAllRepairOrders()
        {
            return _context.RepairOrders.ToList();
        }

        public ICollection<RepairOrder> GetRepairOrdersByDeviceId(int deviceId)
        {
            return _context.RepairOrders.Where(ro => ro.DeviceId == deviceId).ToList();
        }

        public ICollection<RepairOrder> GetRepairOrdersByCustomerId(int customerId)
        {
            return _context.RepairOrders.Where(ro => ro.Device.CustomerId == customerId).ToList();
        }

        public ICollection<RepairOrder> GetUnfinishedRepairOrders()
        {
            return _context.RepairOrders
                .Where(ro => ro.Status == RepairOrderStatus.Received || ro.Status == RepairOrderStatus.InProgress)
                .ToList();
        }

        public RepairOrder CreateRepairOrder(RepairOrder newRepairOrder)
        {
            _context.RepairOrders.Add(newRepairOrder);
            _context.SaveChanges();
            return newRepairOrder;
        }

        public void AddBulkRepairOrders(ICollection<RepairOrder> repairOrders)
        {
            _context.RepairOrders.AddRange(repairOrders);
            _context.SaveChanges();
        }
    }
}

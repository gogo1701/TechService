using System;
using System.Collections.Generic;
using System.Text;
using TechService.Data;
using TechService.Models;

namespace TechService.Services
{
    public class DeviceService
    {
        private readonly TechServiceDbContext _context;
        public DeviceService(TechServiceDbContext context)
        {
            _context = context;
        }
        public Device GetDeviceById(int id)
        {
            return _context.Devices.FirstOrDefault(d => d.Id == id);
        }
        public ICollection<Device> GetAllDevices()
        {
            return _context.Devices.ToList();
        }
        public ICollection<Device> GetDevicesByCustomerId(int customerId)
        {
            return _context.Devices.Where(d => d.CustomerId == customerId).ToList();
        }
        public Device CreateDevice(Device newDevice)
        {
            _context.Devices.Add(newDevice);
            _context.SaveChanges();
            return newDevice;
        }
        public void AddBulkDevices(ICollection<Device> devices)
        {
            _context.Devices.AddRange(devices);
            _context.SaveChanges();
        }
    }
}

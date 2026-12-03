using TechService.Data;
using TechService.Models;
using TechService.Services;

internal class Program
{
    public static void Main(string[] args)
    {
        TechServiceDbContext context = new TechServiceDbContext();

        //DatabaseSeeder seeder = new DatabaseSeeder(context);
        //seeder.Seed();

        CustomerService customerService = new CustomerService(context);
        DeviceService deviceService = new DeviceService(context);
        RepairTaskService repairTaskService = new RepairTaskService(context);
        RepairOrderService repairOrderService = new RepairOrderService(context);

        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("--- All clients and their devices ---");
        var customers = customerService.GetAllCustomers();
        foreach (var customer in customers)
        {
            Console.WriteLine($"Customer: {customer.FullName}, Phone: {customer.Phone}");
            var devices = deviceService.GetDevicesByCustomerId(customer.Id);
            foreach (var device in devices)
            {
                Console.WriteLine($" - Device: {device.Brand} {device.Model}, Serial Number: {device.SerialNumber}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("--- Unfinished repair orders ---");
        var repairOrders = repairOrderService.GetRepairOrdersByStatus(false);
        foreach (var repairOrder in repairOrders)
        {
            var device = deviceService.GetDeviceById(repairOrder.DeviceId);
            var customer = customerService.GetCustomerById(device.CustomerId);
            Console.WriteLine($"Repair Order: {repairOrder.Id}, Customer: {customer.FullName}, Device: {device.Brand} {device.Model}, Problem: {repairOrder.ReportedProblem}, Date: {repairOrder.CreatedOn}");
        }

        Console.WriteLine();
        Console.WriteLine("--- Repair orders and their total cost ---");
        foreach (var repairOrder in repairOrders)
        {
            var tasks = repairTaskService.GetRepairTasksByRepairOrderId(repairOrder.Id);
            decimal totalCost = tasks.Sum(t => t.Price);
            Console.WriteLine($"Repair Order: {repairOrder.Id}, Total Cost: {totalCost}");
        }

        Console.WriteLine();
        Console.WriteLine("--- Repair history for Lenovo ThinkPad T480 (Serial Number: LT480-001) ---");
        var deviceHistory = deviceService.GetDevicesByCustomerId(1).FirstOrDefault(d => d.SerialNumber == "LT480-001");
        var repairOrdersHistory = repairOrderService.GetRepairOrdersByDeviceId(deviceHistory.Id);
        foreach (var repairOrder in repairOrdersHistory)
        {
            var tasks = repairTaskService.GetRepairTasksByRepairOrderId(repairOrder.Id);
            decimal totalCost = tasks.Sum(t => t.Price);
            Console.WriteLine($"Repair Order: {repairOrder.Id}, Total Cost: {totalCost}");
        }
    }
}

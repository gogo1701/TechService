using TechService.Models;

namespace TechService.Data
{
    public class DatabaseSeeder
    {
        private readonly TechServiceDbContext _context;

        public DatabaseSeeder(TechServiceDbContext context)
        {
            _context = context;
        }

        public void Seed()
        {
            SeedCustomers();
            SeedDevices();
            SeedRepairOrders();
            SeedRepairTasks();
        }

        private void SeedCustomers()
        {
            if (_context.Customers.Any())
            {
                return;
            }

            var customers = new List<Customer>
            {
                new Customer
                {
                    FullName = "Иван Петров",
                    Phone = "0898898898",
                    Email = "ivan.petrov@example.com"
                },
                new Customer
                {
                    FullName = "Мария Георгиева",
                    Phone = "0888123456",
                    Email = "maria.georgieva@example.com"
                },
                new Customer
                {
                    FullName = "Николай Димитров",
                    Phone = "0877654321",
                    Email = null
                }
            };

            _context.Customers.AddRange(customers);
            _context.SaveChanges();
        }

        private void SeedDevices()
        {
            if (_context.Devices.Any())
            {
                return;
            }

            var customers = _context.Customers.ToList();

            var devices = new List<Device>
            {
                new Device
                {
                    Brand = "Lenovo",
                    Model = "ThinkPad T480",
                    SerialNumber = "LT480-001",
                    Customer = customers[0]
                },
                new Device
                {
                    Brand = "Dell",
                    Model = "OptiPlex 7070",
                    SerialNumber = "DO7070-002",
                    Customer = customers[0]
                },
                new Device
                {
                    Brand = "HP",
                    Model = "Pavilion 15",
                    SerialNumber = "HP15-003",
                    Customer = customers[1]
                },
                new Device
                {
                    Brand = "Asus",
                    Model = "VivoBook 15",
                    SerialNumber = "AV15-004",
                    Customer = customers[1]
                },
                new Device
                {
                    Brand = "Acer",
                    Model = "Aspire 5",
                    SerialNumber = null,
                    Customer = customers[2]
                }
            };

            _context.Devices.AddRange(devices);
            _context.SaveChanges();
        }

        private void SeedRepairOrders()
        {
            if (_context.RepairOrders.Any())
            {
                return;
            }

            var devices = _context.Devices.ToList();

            var repairOrders = new List<RepairOrder>
            {
                new RepairOrder
                {
                    Device = devices[0],
                    ReportedProblem = "Прегрява и се изключва при натоварване.",
                    CreatedOn = new DateTime(2026, 11, 2),
                    Status = RepairOrderStatus.Completed
                },
                new RepairOrder
                {
                    Device = devices[0],
                    ReportedProblem = "Вентилаторът издава силен шум.",
                    CreatedOn = new DateTime(2026, 11, 20),
                    Status = RepairOrderStatus.Received
                },
                new RepairOrder
                {
                    Device = devices[1],
                    ReportedProblem = "Операционната система не стартира.",
                    CreatedOn = new DateTime(2026, 11, 5),
                    Status = RepairOrderStatus.Completed
                },
                new RepairOrder
                {
                    Device = devices[2],
                    ReportedProblem = "Появява се син екран при работа.",
                    CreatedOn = new DateTime(2026, 11, 23),
                    Status = RepairOrderStatus.Received
                },
                new RepairOrder
                {
                    Device = devices[3],
                    ReportedProblem = "Батерията не се зарежда.",
                    CreatedOn = new DateTime(2026, 11, 25),
                    Status = RepairOrderStatus.Received
                },
                new RepairOrder
                {
                    Device = devices[4],
                    ReportedProblem = "Устройството работи много бавно.",
                    CreatedOn = new DateTime(2026, 11, 10),
                    Status = RepairOrderStatus.Completed
                }
            };

            _context.RepairOrders.AddRange(repairOrders);
            _context.SaveChanges();
        }

        private void SeedRepairTasks()
        {
            if (_context.RepairTasks.Any())
            {
                return;
            }

            var repairOrders = _context.RepairOrders.ToList();

            var repairTasks = new List<RepairTask>
            {
                new RepairTask
                {
                    RepairOrder = repairOrders[0],
                    Description = "Почистване на охладителната система от натрупан прах, демонтаж и почистване на вентилатора, проверка на въздушния поток и измерване на температурите при продължително натоварване.",
                    Price = 40.00m
                },
                new RepairTask
                {
                    RepairOrder = repairOrders[0],
                    Description = "Смяна на термопаста",
                    Price = 25.00m
                },
                new RepairTask
                {
                    RepairOrder = repairOrders[1],
                    Description = "Диагностика на вентилатора",
                    Price = 30.00m
                },
                new RepairTask
                {
                    RepairOrder = repairOrders[1],
                    Description = "Смяна на вентилатор",
                    Price = 70.00m
                },
                new RepairTask
                {
                    RepairOrder = repairOrders[2],
                    Description = "Преинсталация на операционната система",
                    Price = 60.00m
                },
                new RepairTask
                {
                    RepairOrder = repairOrders[2],
                    Description = "Инсталиране на драйвери",
                    Price = 20.00m
                },
                new RepairTask
                {
                    RepairOrder = repairOrders[3],
                    Description = "Диагностика на хардуера",
                    Price = 25.00m
                },
                new RepairTask
                {
                    RepairOrder = repairOrders[3],
                    Description = "Тест на оперативната памет",
                    Price = 15.00m
                },
                new RepairTask
                {
                    RepairOrder = repairOrders[4],
                    Description = "Ремонт на буксата за зареждане",
                    Price = 80.00m
                },
                new RepairTask
                {
                    RepairOrder = repairOrders[4],
                    Description = "Почистване на платката",
                    Price = 30.00m
                },
                new RepairTask
                {
                    RepairOrder = repairOrders[5],
                    Description = "Смяна на SSD",
                    Price = 50.00m
                },
                new RepairTask
                {
                    RepairOrder = repairOrders[5],
                    Description = "Клониране на данните",
                    Price = 40.00m
                }
            };

            _context.RepairTasks.AddRange(repairTasks);
            _context.SaveChanges();
        }
    }
}

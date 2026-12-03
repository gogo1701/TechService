using TechService.Data;
using TechService.Models;

namespace TechService.Services
{
    public class CustomerService
    {
        private readonly TechServiceDbContext _context;

        public CustomerService(TechServiceDbContext context)
        {
            _context = context;
        }

        public Customer GetCustomerById(int id)
        {
            return _context.Customers.FirstOrDefault(c => c.Id == id);
        }

        public ICollection<Customer> GetAllCustomers()
        {
            return _context.Customers.ToList();
        }

        public ICollection<Customer> GetCustomersByName(string name)
        {
            return _context.Customers.Where(c => c.FullName.Contains(name)).ToList();
        }

        public Customer CreateCustomer(Customer newCustomer)
        {
            _context.Customers.Add(newCustomer);
            _context.SaveChanges();
            return newCustomer;
        }

        public void AddBulkCustomers(ICollection<Customer> customers)
        {
            _context.Customers.AddRange(customers);
            _context.SaveChanges();
        }
    }
}

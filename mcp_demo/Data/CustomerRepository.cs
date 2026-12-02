using System;
using System.Collections.Generic;
using System.Text;

namespace mcp_demo.Data
{
    public class CustomerRepository
    {
        private readonly List<Customer> _customers = new()
        {
            new Customer(1, "John Doe", "john.doe@example.com", "USA"),
            new Customer(2, "Jane Smith", "jane.smith@example.com", "Canada"),
            new Customer(3, "Alice Johnson", "alice.johnson@example.com", "UK"),
            new Customer(4, "Bob Brown", "bob.brown@example.com", "Australia"),
        };

        public readonly List<Order> _orders = new()
        {
            new Order(1, 1, "Product A", 100.00m, 10.00m, 90.00m, DateTime.Now.AddDays(-10)),
            new Order(2, 1, "Product B", 200.00m, 20.00m, 180.00m, DateTime.Now.AddDays(-5)),
            new Order(3, 2, "Product C", 150.00m, 15.00m, 135.00m, DateTime.Now.AddDays(-7)),
            new Order(4, 3, "Product D", 300.00m, 30.00m, 270.00m, DateTime.Now.AddDays(-3)),
        };


        public Customer? GetCustomerById(int id)=>        
             _customers.FirstOrDefault(c => c.Id == id);
        

        public IEnumerable<Customer> Search(string query) =>
             _customers.Where(c =>
            c.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            c.Email.Contains(query, StringComparison.OrdinalIgnoreCase));


        public IEnumerable<Order> GetOrdersForCustomer(int customerId) =>
            _orders.Where(o => o.CustomerId == customerId);


    }
}

using OrderFlow.Api.Exceptions;

namespace OrderFlow.Api.Models
{
    public class Customer
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Address { get; private set; }
        public string Email { get; private set; }

        public List<Order> Orders { get; private set; } = new();
        public Customer(string name, string address, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ValidationException("Name is required.");
            if (name.Length > 150)
                throw new ValidationException("Name must be at most 150 characters.");

            if (string.IsNullOrWhiteSpace(address))
                throw new ValidationException("Address is required.");
            if (address.Length > 200)
                throw new ValidationException("Address must be at most 200 characters.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ValidationException("Email is required.");
            if (email.Length > 200)
                throw new ValidationException("Email must be at most 200 characters.");
            if (!HasValidEmailFormat(email))
                throw new ValidationException("Email format is not valid.");

            Name = name;
            Address = address;
            Email = email;
        }
        private static bool HasValidEmailFormat(string email)
        {
            var at = email.IndexOf('@');
            return at > 0                          
                && at == email.LastIndexOf('@')    
                && at < email.Length - 1;          
        }

        public void AddOrder(Order order)
        {
            if (order is null)
                throw new ArgumentNullException("order cant be null");

            Orders.Add(order);
        }
    }
}

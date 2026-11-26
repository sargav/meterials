using System.ComponentModel.DataAnnotations;

namespace Core.Models
{
    public class Customer
    {
        public string CustomerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string LicenseNumber { get; set; }
        public string Password { get; set; }
        public ICollection<Rental>? Rentals { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Core.Models
{
    public class Car
    {
        public int CarId { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string LicensePlate { get; set; }
        public decimal RentalPricePerDay { get; set; }
        public bool AvailabilityStatus { get; set; }
        public string Location { get; set; }
        public ICollection<Rental>? Rentals { get; set; }
    }
}

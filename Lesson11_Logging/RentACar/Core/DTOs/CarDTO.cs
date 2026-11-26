using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Models;

namespace Core.DTOs
{
    public class CarDTO
    {
        public int CarId { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string LicensePlate { get; set; }
        public decimal RentalPricePerDay { get; set; }
        public bool AvailabilityStatus { get; set; }
        public string Location { get; set; }
    }
}

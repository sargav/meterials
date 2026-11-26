using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.CreateModels
{
    public class CarCreateModel
    {
        [Required]
        public string Make { get; set; }

        [Required]
        public string Model { get; set; }

        [Range(1990, 2030)]
        public int Year { get; set; }

        [Required]
        [RegularExpression(@"^[A-Z0-9-]{6,10}$")]
        public string LicensePlate { get; set; }

        [Range(1, 10000)]
        public decimal RentalPricePerDay { get; set; }

        [Required]
        public string Location { get; set; }
    }
}

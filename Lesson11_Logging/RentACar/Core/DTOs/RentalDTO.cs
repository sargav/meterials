using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Models;

namespace Core.DTOs
{
    public class RentalDTO
    {
        public int RentalId { get; set; }
        public CustomerDTO Customer { get; set; }
        public CarDTO Car { get; set; }
        public DateTime RentalStartDate { get; set; }
        public DateTime RentalEndDate { get; set; }
        public decimal TotalAmount { get; set; }
    }
}

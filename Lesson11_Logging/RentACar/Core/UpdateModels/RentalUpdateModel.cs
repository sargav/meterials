using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.UpdateModels
{
    public class RentalUpdateModel
    {
        public int RentalId { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public DateTime RentalStartDate { get; set; }
        public DateTime RentalEndDate { get; set; }
    }
}

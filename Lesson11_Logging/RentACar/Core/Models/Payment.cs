using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Core.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        //[ForeignKey("Rental")]
        public int RentalId { get; set; }
        public Rental Rental { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
    }
}

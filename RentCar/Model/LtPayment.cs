using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentCar.Model
{
    public class LtPayment
    {
        [Key]
        [MaxLength(36)]
        public string Payment_id { get; set; }
        
        public DateTime payment_date { get; set; }  

        public double amount { get; set; }

        [MaxLength(100)]
        public string payment_method { get; set; }

        [ForeignKey(nameof(TrRental))]
        [MaxLength(36)]
        public string Rental_id { get; set; }

    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentCar.Model
{
    public class TrRental
    {
        [Key]
        [MaxLength(36)]
        public string Rental_id { get; set; }
        public DateTime rental_date { get; set; }
        public DateTime return_date { get; set; }
        public decimal total_price { get; set; }
        public bool payment_status { get; set; }

        [ForeignKey(nameof(MsCustomer))]
        [MaxLength(36)]
        public string Customer_id { get; set; }
        public MsCustomer MsCustomer { get; set; }

        [ForeignKey(nameof(MsCar))]
        [MaxLength(36)]
        public string Car_id { get; set; }
        public MsCar MsCar { get; set; }
    }
}

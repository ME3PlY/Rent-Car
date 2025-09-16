using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentCar.Model
{
    public class TrMaintenance
    {
        [Key]
        [MaxLength(36)]
        public string Maintance_id { get; set; }

        public DateTime maintenance_date { get; set; }

        [MaxLength(4000)]
        public string description { get; set; }

        public decimal cost { get; set; }

        [ForeignKey(nameof(MsCar))]
        [MaxLength(36)]
        public string Car_id { get; set; }

        [ForeignKey(nameof(MsEmployee))]
        [MaxLength(36)]
        public string Employee_id { get; set; }
    }
}

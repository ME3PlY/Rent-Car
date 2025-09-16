using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentCar.Model
{
    public class MsCarImages
    {
        [Key]
        [MaxLength(36)]
        public string image_car_id { get; set; }

        [ForeignKey(nameof(MsCar))]
        [MaxLength(36)]
        public string Car_id { get; set; }

        [MaxLength(2000)]
        public string image_link { get; set; }
    }
}

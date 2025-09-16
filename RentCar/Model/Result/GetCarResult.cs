using System.ComponentModel.DataAnnotations;

namespace RentCar.Model.Result
{
    public class GetCarResult
    {
        public string car_id { get; set; }
        public string car_name { get; set; }
        public decimal car_price_per_day { get; set; }
        public string car_image_link { get; set; }
        public bool car_status {  get; set; }
    }
}

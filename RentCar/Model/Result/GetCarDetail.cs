namespace RentCar.Model.Result
{
    public class GetCarDetail
    {
        public string car_image_link { get; set; }
        public string car_model { get; set; }
        //nama mobil + model mobil
        public string car_name { get; set; }
        //nama mobil + model mobil + tahun mobil
        public string car_transmission { get; set; }
        public string car_number_of_car_seats { get; set; }
        public string customer_info { get; set; }
        //nama + email
        public string tr_rent_date { get; set; }
        //rental + return
        public string car_price_per_day { get; set; }
        public string tr_total_price { get; set; }
        public bool car_status {  get; set; }
    }
}

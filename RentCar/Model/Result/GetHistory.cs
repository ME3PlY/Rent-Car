namespace RentCar.Model.Result
{
    public class GetHistory
    {
        public string tr_rent_date { get; set; }
        //rental + return
        public string car_name { get; set; }
        //nama mobil + model mobil + tahun mobil
        public string car_price_per_day { get; set; }
        public int hari {  get; set; }
        // total / price per day
        public string tr_total_price {  get; set; }
        public bool tr_payment_status { get; set; }
    }
}

namespace RentCar.Model.Request
{
    public class RegisterCustomer
    {
        public string name { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string phone { get; set; }
        public string address { get; set; }
        public string license { get; set; }
    }
}

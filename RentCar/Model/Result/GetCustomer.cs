using System.ComponentModel.DataAnnotations;

namespace RentCar.Model.Result
{
    public class GetCustomer
    {
        public string Customer_id { get; set; }

        public string email { get; set; }

        public string password { get; set; }

        //public bool status { get; set; }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RentCar.Data;
using RentCar.Model.Result;
//using System.Data.Entity;
using Microsoft.EntityFrameworkCore;
    
namespace RentCar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CarController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("filter/")]
        public async Task<ActionResult<IEnumerable<GetCarResult>>> Get
            (
                [FromQuery] DateTime? startDate,
                [FromQuery] DateTime? endDate,
                [FromQuery] int? Year
            )
        {
            var listCar = _context.TrRental.Include(x => x.MsCar).AsQueryable();

            if (startDate.HasValue && endDate.HasValue)
            {
                listCar = listCar.Where(x => x.rental_date >= startDate.Value && x.return_date <= endDate.Value);
            }

            if (Year.HasValue)
            {
                listCar = listCar.Where(x => x.MsCar.year == Year.Value);
            }

            var finalListCar = await listCar.Select(x => new GetCarResult
            {
                car_id = x.Car_id,
                car_name = $"{x.MsCar.name} {x.MsCar.model} {x.MsCar.year}",
                car_price_per_day = x.MsCar.price_per_day,
                car_image_link = _context.MsCarImages.Where(img => img.Car_id == x.Car_id).Select(img => img.image_link).FirstOrDefault() ?? "There is no image link",
                car_status = x.MsCar.status
            }).Distinct().ToListAsync();

            var response = new ApiResponse<IEnumerable<GetCarResult>>
            {
                StatusCode = StatusCodes.Status200OK,
                RequestMethod = HttpContext.Request.Method,
                Data = finalListCar
            };
            return Ok(response);
        }

        [HttpGet("detail/")]
        public async Task<ActionResult<GetCarDetail>> GetC (string car_id)
        {
            var carDetails = await _context.TrRental
                .Include(x => x.MsCar)
                .Include(x => x.MsCustomer)
                .Where(x => x.Car_id == car_id)
                .Select(x => new GetCarDetail
                {
                    car_image_link = _context.MsCarImages.Where(img => img.Car_id == x.Car_id).Select(img => img.image_link).FirstOrDefault() ?? "There is no image link",
                    car_model = $"{x.MsCar.name} {x.MsCar.model}",
                    car_name = $"{x.MsCar.name} {x.MsCar.model} {x.MsCar.year}",
                    car_transmission = x.MsCar.transmission,
                    car_number_of_car_seats = $"{x.MsCar.number_of_car_seats} penumpang",
                    customer_info = $"{x.MsCustomer.name} ({x.MsCustomer.email})",
                    tr_rent_date = $"{x.rental_date.ToString("yyyy-MM-dd")} sampai {x.return_date.ToString("yyyy-MM-dd")}",
                    car_price_per_day = $"Rp. {x.MsCar.price_per_day.ToString("F3")} / hari",
                    tr_total_price = $"Rp. {x.total_price.ToString("F3")}",
                    car_status = x.MsCar.status
                }).FirstOrDefaultAsync();

            var response = new ApiResponse<GetCarDetail>
            {
                StatusCode = StatusCodes.Status200OK,
                RequestMethod = HttpContext.Request.Method,
                Data = carDetails
            };

            return Ok(response);
        }

        [HttpGet("history/")]
        public async Task<ActionResult<GetHistory>> GetH(string customer_id)
        {
            var history = await _context.TrRental
                .Include(x => x.MsCar)
                .Include(x => x.MsCustomer)
                .Where(x => x.Customer_id == customer_id)
                .Select(x => new GetHistory
                {
                    tr_rent_date = $"{x.rental_date.ToString("yyyy-MM-dd")} sampai {x.return_date.ToString("yyyy-MM-dd")}",
                    car_name = $"{x.MsCar.name} {x.MsCar.model} {x.MsCar.year}",
                    car_price_per_day = $"Rp. {x.MsCar.price_per_day.ToString("F3")} / hari",
                    hari = (int)(x.total_price / x.MsCar.price_per_day),
                    tr_total_price = $"Rp. {x.total_price.ToString("F3")}",
                    tr_payment_status = x.payment_status
                }).ToListAsync();

            var response = new ApiResponse<IEnumerable<GetHistory>>
            {
                StatusCode = StatusCodes.Status200OK,
                RequestMethod = HttpContext.Request.Method,
                Data = history
            };
            return Ok(response);
        }
    }
}

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using RentCar.Data;
using RentCar.Model.Request;
using RentCar.Model.Result;
//using System.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using RentCar.Model;

namespace RentCar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthentificationController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AuthentificationController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LogIN loginRequest)
        {
            bool canConnect = await _context.Database.CanConnectAsync();

            if (loginRequest == null)
            {
                return BadRequest("Invalid request");
            }

            var customer = await _context.MsCustomer.FirstOrDefaultAsync(x => x.email == loginRequest.email);

            if (customer == null)
            {
                return NotFound("Customer Not Found");
            }

            if (!verifyPass(loginRequest.password, customer.password))
            {
                return Unauthorized("Wrong Password");
            }

            var CustomerData = new GetCustomer
            {
                Customer_id = customer.Customer_id,
                email = customer.email,
                password = customer.password
            };

            var response = new ApiResponse<GetCustomer>
            {
                StatusCode = StatusCodes.Status200OK,
                RequestMethod = HttpContext.Request.Method,
                Data = CustomerData
            };
            return Ok(response);
        }
        private bool verifyPass(string password, string storedPass)
        {
            return password == storedPass;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterCustomer registerUserData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var exist = await _context.MsCustomer.AnyAsync(x => x.email == registerUserData.email);

            if (exist)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Email already registered"
                });
            }

            string newCustomerId = await GenerateNewCustomerId();

            var newCustomer = new MsCustomer
            {
                Customer_id = newCustomerId,
                email = registerUserData.email,
                password = registerUserData.password,
                name = registerUserData.name,
                phone_number = registerUserData.phone,
                address = registerUserData.address,
                driver_license_number = registerUserData.license
            };

            _context.MsCustomer.Add(newCustomer);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Registration successful"
            });
        }

        private async Task<string> GenerateNewCustomerId()
        {
            var lastCustomer = await _context.MsCustomer
                                    .Where(x => x.Customer_id.StartsWith("CUS"))
                                    .OrderByDescending(x => x.Customer_id.Substring(3))
                                    .FirstOrDefaultAsync();

            int nextID = 1;

            if (lastCustomer != null)
            {
                int.TryParse(lastCustomer.Customer_id.Substring(3), out nextID);
                nextID++;
            }

            return $"CUS{nextID:D3}";
        }

    }
}

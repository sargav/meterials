using Core.CreateModels;
using Core.Models;
using Core.Services;
using Core.UpdateModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RentalController : ControllerBase
    {
        IRentalService _rentalService;
        public RentalController(IRentalService rentalService)
        {
            _rentalService = rentalService;
        }
        [HttpGet]
        public IActionResult GetAsync()
        {
            var rentals = _rentalService.GetRentalsAsync();
            return Ok(rentals);
        }
        [HttpPost]
        public IActionResult CreateRentalAsync([FromBody] RentalCreateModel rental)
        {
            _rentalService.CreateRentalAsync(rental);
            // Logic to create a rental would go here
            return Ok("Rental created successfully.");
        }
        [HttpPut]
        public IActionResult UpdateRentalAsync([FromBody] RentalUpdateModel model)
        {
            try
            {
                var result = _rentalService.UpdateRentalAsync(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

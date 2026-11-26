using Core.CreateModels;
using Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarController : ControllerBase
    {
        ICarService carService;
        public CarController(ICarService carService)
        {
            this.carService = carService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            var cars = await carService.GetCarsAsync();
            return Ok(cars);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCarAsync([FromBody] CarCreateModel car)
        {
            var addedCar = await carService.CreateCarAsync(car);
            return Ok(addedCar);
        }
    }
}

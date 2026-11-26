using Core.CreateModels;
using Core.Models;
using Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        ICustomerService _customerService;
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public IActionResult GetAsync()
        {
            var custs = _customerService.GetAllCustomersAsync();
            return Ok(custs);
        }
        [HttpPost]
        public IActionResult CreateCustomerAsync([FromBody] CustomerCreateModel customer)
        {
            var addedCust = _customerService.CreateCustomerAsync(customer);
            // Logic to create a customer would go here
            return Ok(addedCust);
        }
    }
}

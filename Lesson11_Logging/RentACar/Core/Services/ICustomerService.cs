using Core.CreateModels;
using Core.DTOs;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Services
{
    public interface ICustomerService
    {
        Task<CustomerDTO> CreateCustomerAsync(CustomerCreateModel model);
        Task<CustomerDTO> GetCustomerByIdAsync(string id);
        Task<List<CustomerDTO>> GetAllCustomersAsync();
    }
}

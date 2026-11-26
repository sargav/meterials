using Core.CreateModels;
using Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Services
{
    public interface ICarService
    {
        Task<CarDTO> CreateCarAsync(CarCreateModel car);
        Task<List<CarDTO>> GetCarsAsync();
    }
}

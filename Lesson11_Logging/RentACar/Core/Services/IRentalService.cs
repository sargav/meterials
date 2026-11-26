using Core.CreateModels;
using Core.DTOs;
using Core.Models;
using Core.UpdateModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Services
{
    public interface IRentalService
    {
        Task<RentalDTO> CreateRentalAsync(RentalCreateModel model);
        Task<RentalDTO> UpdateRentalAsync(RentalUpdateModel model);
        Task<List<RentalDTO>> GetRentalsAsync();
    }
}

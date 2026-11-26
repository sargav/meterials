using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Repositories
{
    public interface IRentalRepository
    {
        Task<List<Rental>> GetAllAsync();

        Task<Rental?> GetByIdAsync(int id);

        Task AddAsync(Rental rental);

        void Update(Rental rental);

        Task DeleteAsync(int id);
    }
}

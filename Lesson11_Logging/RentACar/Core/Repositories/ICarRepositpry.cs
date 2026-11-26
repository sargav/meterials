using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Repositories
{
    public interface ICarRepository
    {
        Task<List<Car>> GetAllAsync();

        Task<Car?> GetByIdAsync(int id);

        Task AddAsync(Car car);

        void Update(Car car);

        Task DeleteAsync(int id);

        Task<Car?> GetAvailableCarAsync(string make, string model);
    }
}

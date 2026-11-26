using Core.Models;
using Core.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public class CarRepository : ICarRepository
    {
        private readonly CarRentalDbContext _context;

        public CarRepository(CarRentalDbContext context)
        {
            _context = context;
        }

        public async Task<List<Car>> GetAllAsync()
        {
            return await _context.Cars.ToListAsync();
        }

        public async Task<Car?> GetByIdAsync(int id)
        {
            return await _context.Cars.FindAsync(id);
        }

        public async Task AddAsync(Car car)
        {
            await _context.Cars.AddAsync(car);
        }

        public void Update(Car car)
        {
            _context.Cars.Update(car);
        }

        public async Task DeleteAsync(int id)
        {
            var car = await _context.Cars.FindAsync(id);

            if (car != null)
            {
                _context.Cars.Remove(car);
            }
        }

        public async Task<Car?> GetAvailableCarAsync(string make, string model)
        {
            return await _context.Cars
                .FirstOrDefaultAsync(c =>
                    c.Make == make &&
                    c.Model == model &&
                    c.AvailabilityStatus == true);
        }
    }
}

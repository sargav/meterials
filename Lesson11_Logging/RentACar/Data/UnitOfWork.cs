using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core;

namespace Data
{
    public class UnitOfWork : IUnitOfWork
    {
        CarRentalDbContext context;
        public UnitOfWork(CarRentalDbContext context)
        {
            this.context = context;
        }

        public async Task CommitAsync()
        {
            await context.SaveChangesAsync();

        }
    }
}

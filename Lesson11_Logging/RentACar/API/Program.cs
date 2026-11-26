using API.Middlewares;
using Core;
using Core.Repositories;
using Core.Services;
using Core.Validators;
using Data;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Service;

namespace API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .WriteTo.File(
                    "Logs/log-.txt",
                    rollingInterval: RollingInterval.Day)
                .CreateLogger();

            var builder = WebApplication.CreateBuilder(args);

            builder.Host.UseSerilog();

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<CarRentalDbContext>(options =>
                options.UseSqlite(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<ICarRepository, Data.Repositories.CarRepository>();
            builder.Services.AddScoped<ICustomerRepository, Data.Repositories.CustomerRepository>();
            builder.Services.AddScoped<IRentalRepository, Data.Repositories.RentalRepository>();

            builder.Services.AddScoped<IRentalService, Service.RentalService>();
            builder.Services.AddScoped<ICustomerService, Service.CustomerService>();
            builder.Services.AddScoped<ICarService, CarService>();

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            builder.Services.AddAutoMapper(typeof(MappingProfile));
            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddValidatorsFromAssemblyContaining<CustomerCreateModelValidator>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<ExceptionMiddleware>();

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.UseMiddleware<ExecutionTimeMiddleware>();

            app.MapControllers();

            app.Run();
        }
    }
}

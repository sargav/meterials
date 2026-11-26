using AutoMapper;
using Core;
using Core.CreateModels;
using Core.DTOs;
using Core.Models;
using Core.Repositories;
using Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Exceptions;
using Microsoft.Extensions.Logging;

namespace Service
{
    public class CarService : ICarService
    {
        private readonly ICarRepository _carRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CarService> _logger;

        public CarService(
            ICarRepository carRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CarService> logger)
        {
            _carRepository = carRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<CarDTO>> GetCarsAsync()
        {
            _logger.LogInformation("Getting all cars from the repository.");
            var cars = await _carRepository.GetAllAsync();
            _logger.LogInformation("Retrieved {CarCount} cars from the repository.", cars.Count);
            return _mapper.Map<List<CarDTO>>(cars);
        }

        public async Task<CarDTO> CreateCarAsync(CarCreateModel? carModel)
        {
            if (carModel == null)
            {
                _logger.LogWarning("Car creation failed because the request body was empty.");
                throw new ValidationException("Car data is required");
            }

            if (string.IsNullOrWhiteSpace(carModel.Make) ||
                string.IsNullOrWhiteSpace(carModel.Model))
            {
                _logger.LogWarning("Car creation failed because make or model was missing.");
                throw new ValidationException("Make and Model are required");
            }

            if (carModel.RentalPricePerDay <= 0)
            {
                _logger.LogWarning("Car creation failed because rental price {RentalPricePerDay} is invalid.", carModel.RentalPricePerDay);
                throw new ValidationException("Rental price must be greater than 0");
            }

            _logger.LogInformation("Creating car with make {Make} and model {Model}.", carModel.Make, carModel.Model);
            var car = _mapper.Map<Car>(carModel);

            // ברירת מחדל עסקית
            car.AvailabilityStatus = true;

            await _carRepository.AddAsync(car);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Car with id {CarId} was created successfully.", car.CarId);
            return _mapper.Map<CarDTO>(car);
        }
    }
}

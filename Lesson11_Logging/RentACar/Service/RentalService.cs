using Core.Models;
using Core.Repositories;
using Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core;
using Core.CreateModels;
using Core.DTOs;
using AutoMapper;
using Core.UpdateModels;
using Core.Exceptions;
using Microsoft.Extensions.Logging;

namespace Service
{
    public class RentalService : IRentalService
    {
        private readonly ICarRepository _carRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IRentalRepository _rentalRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<RentalService> _logger;

        public RentalService(
            ICarRepository carRepository,
            ICustomerRepository customerRepository,
            IRentalRepository rentalRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<RentalService> logger)
        {
            _carRepository = carRepository;
            _customerRepository = customerRepository;
            _rentalRepository = rentalRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<RentalDTO> CreateRentalAsync(RentalCreateModel? model)
        {
            if (model == null)
            {
                _logger.LogWarning("Rental creation failed because the request body was empty.");
                throw new ValidationException("Rental data is required");
            }

            if (model.RentalEndDate < model.RentalStartDate)
            {
                _logger.LogWarning("Rental creation failed because end date {RentalEndDate} is before start date {RentalStartDate}.", model.RentalEndDate, model.RentalStartDate);
                throw new ValidationException("End date must be after start date");
            }

            if (string.IsNullOrWhiteSpace(model.CustomerId))
            {
                _logger.LogWarning("Rental creation failed because customer id was missing.");
                throw new ValidationException("Customer ID is required");
            }

            _logger.LogInformation("Creating rental for customer {CustomerId}.", model.CustomerId);
            //_logger.LogInformation("Creating rental for customer" + model.CustomerId);
            var customer = await _customerRepository.GetByIdAsync(model.CustomerId);

            if (customer == null)
            {
                _logger.LogWarning("Rental creation failed because customer {CustomerId} was not found.", model.CustomerId);
                throw new NotFoundException("Customer not found");
            }

            var car = await _carRepository.GetAvailableCarAsync(model.Make, model.Model);

            if (car == null)
            {
                _logger.LogWarning("Rental creation failed because no available car was found for make {Make} and model {Model}.", model.Make, model.Model);
                throw new NotFoundException("No available car found");
            }

            var rental = _mapper.Map<Rental>(model);

            rental.CarId = car.CarId;
            rental.CustomerId = customer.CustomerId;

            rental.TotalAmount =
                (model.RentalEndDate - model.RentalStartDate).Days
                * car.RentalPricePerDay;

            await _rentalRepository.AddAsync(rental);
            await _unitOfWork.CommitAsync();

            rental.Car = car;

            _logger.LogInformation("Rental with id {RentalId} was created successfully.", rental.RentalId);
            return _mapper.Map<RentalDTO>(rental);
        }
        public async Task<List<RentalDTO>> GetRentalsAsync()
        {
            _logger.LogInformation("Getting all rentals from the repository.");
            var rentals = await _rentalRepository.GetAllAsync();
            _logger.LogInformation("Retrieved {RentalCount} rentals from the repository.", rentals.Count);
            return _mapper.Map<List<RentalDTO>>(rentals);
        }

        public async Task<RentalDTO> UpdateRentalAsync(RentalUpdateModel? model)
        {
            if (model == null)
            {
                _logger.LogWarning("Rental update failed because the request body was empty.");
                throw new ValidationException("Rental data is required");
            }

            _logger.LogInformation("Updating rental with id {RentalId}.", model.RentalId);
            var rental = await _rentalRepository.GetByIdAsync(model.RentalId);

            if (rental == null)
            {
                _logger.LogWarning("Rental update failed because rental {RentalId} was not found.", model.RentalId);
                throw new NotFoundException("Rental not found");
            }

            if (model.RentalEndDate < model.RentalStartDate)
            {
                _logger.LogWarning("Rental update failed because end date {RentalEndDate} is before start date {RentalStartDate}.", model.RentalEndDate, model.RentalStartDate);
                throw new ValidationException("End date must be after start date");
            }

            var car = await _carRepository.GetAvailableCarAsync(model.Make, model.Model);

            if (car == null)
            {
                _logger.LogWarning("Rental update failed because no available car was found for make {Make} and model {Model}.", model.Make, model.Model);
                throw new NotFoundException("Car not available");
            }

            rental.CarId = car.CarId;
            rental.RentalStartDate = model.RentalStartDate;
            rental.RentalEndDate = model.RentalEndDate;

            rental.TotalAmount =
                (model.RentalEndDate - model.RentalStartDate).Days
                * car.RentalPricePerDay;

            _rentalRepository.Update(rental);
            await _unitOfWork.CommitAsync();

            rental.Car = car;

            _logger.LogInformation("Rental with id {RentalId} was updated successfully.", rental.RentalId);
            return _mapper.Map<RentalDTO>(rental);
        }
    }
}

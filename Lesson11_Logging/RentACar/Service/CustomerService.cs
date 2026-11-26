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
using Core.Exceptions;
using Microsoft.Extensions.Logging;

namespace Service
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CustomerService> _logger;

        public CustomerService(
            ICustomerRepository customerRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CustomerService> logger)
        {
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CustomerDTO> CreateCustomerAsync(CustomerCreateModel? model)
        {
            if (model == null)
            {
                _logger.LogWarning("Customer creation failed because the request body was empty.");
                throw new ValidationException("Customer data is required");
            }

            if (string.IsNullOrWhiteSpace(model.FirstName))
            {
                _logger.LogWarning("Customer creation failed because first name was missing.");
                throw new ValidationException("First Name is required");
            }

            if (string.IsNullOrWhiteSpace(model.LastName))
            {
                _logger.LogWarning("Customer creation failed because last name was missing.");
                throw new ValidationException("Last Name is required");
            }

            if (string.IsNullOrWhiteSpace(model.Email))
            {
                _logger.LogWarning("Customer creation failed because email was missing.");
                throw new ValidationException("Email is required");
            }

            _logger.LogInformation("Creating a new customer.");
            var customer = _mapper.Map<Customer>(model);

            await _customerRepository.AddAsync(customer);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Customer with id {CustomerId} was created successfully.", customer.CustomerId);
            return _mapper.Map<CustomerDTO>(customer);
        }

        public async Task<CustomerDTO> GetCustomerByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                _logger.LogWarning("Customer lookup failed because id was missing.");
                throw new ValidationException("Id is required");
            }

            _logger.LogInformation("Getting customer with id {CustomerId}.", id);
            var customer = await _customerRepository.GetByIdAsync(id);

            if (customer == null)
            {
                _logger.LogWarning("Customer with id {CustomerId} was not found.", id);
                throw new NotFoundException($"Customer with id {id} was not found");
            }

            _logger.LogInformation("Customer with id {CustomerId} was found.", id);
            return _mapper.Map<CustomerDTO>(customer);
        }

        public async Task<List<CustomerDTO>> GetAllCustomersAsync()
        {
            _logger.LogInformation("Getting all customers from the repository.");
            var customers = await _customerRepository.GetAllAsync();

            if (customers == null || !customers.Any())
            {
                _logger.LogWarning("No customers were found.");
                throw new NotFoundException("No customers found");
            }

            _logger.LogInformation("Retrieved {CustomerCount} customers from the repository.", customers.Count);
            return _mapper.Map<List<CustomerDTO>>(customers);
        }
    }
}

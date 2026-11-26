using AutoMapper;
using Core.CreateModels;
using Core.DTOs;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Rental, RentalDTO>();
            CreateMap<RentalCreateModel, Rental>();
            CreateMap<CarCreateModel, Car>();
            CreateMap<Car, CarDTO>();
            CreateMap<Customer, CustomerDTO>();
            CreateMap<CustomerCreateModel, Customer>();
        }
    }
}

using AutoMapper;
using Banking.Applications.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Applications.Mapping
{
    using Banking = global::Banking.Domain.Enities.Banking;
public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Banking, BankingDto>();
            CreateMap<CreateBankingDto, Banking>();
            CreateMap<UpdateBankingDto, Banking>();
        }
    }
}

using AutoMapper;
using Banking.Applications.DTOs;
using Banking.Applications.Interfaces;
using Banking.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Applications.Services
{
    using Banking = global::Banking.Domain.Enities.Banking;

    public class BankingService : IBankingService
    {
        private readonly IBankingRepository repository;
        private readonly IMapper mapper;

        public BankingService(IBankingRepository repository, IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }

        public BankingDto Create(CreateBankingDto dto)
        {
            if (repository.AccountNumberExists(dto.AccountNumber))
                throw new InvalidOperationException("Account number already exists");

            var banking = mapper.Map<Banking>(dto);
            repository.Add(banking);
            return mapper.Map<BankingDto>(banking);
        }

        public bool Delete(int id)
        {
            var banking = repository.GetById(id);
            if (banking == null) return false;

            repository.Delete(banking);
            return true;
        }

        public List<BankingDto> GetAll()
        {
            return mapper.Map<List<BankingDto>>(repository.GetAll());
        }

        public BankingDto? GetById(int id)
        {
            var banking = repository.GetById(id);
            return banking == null ? null : mapper.Map<BankingDto>(banking);
        }

        public bool Update(int id, UpdateBankingDto dto)
        {
            var banking = repository.GetById(id);
            if (banking == null) return false;

            mapper.Map(dto, banking);
            repository.Update(banking);
            return true;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClinicApp.Application.DTOs.Clinics;
using ClinicApp.Application.Interfaces;
using ClinicApp.Application.Repositories;
using ClinicApp.Domain.Entities;
using ClinicApp.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.Persistence.Services
{
    public class ClinicAppService : IClinicAppService
    {

        
        private readonly ClinicAppDbContext _context;
        private readonly IClinicRepository _clinicRepository;

        public ClinicAppService(IClinicRepository  clinicRepository, ClinicAppDbContext context)
        {
            _clinicRepository = clinicRepository;
            _context = context;
        }

        // public async Task<Clinic> ClinicGetByIdAsync(int id)
        // {
        //     var model = await _context.Clinics
        //                 .Include(c => c.Doctors)
        //                 .FirstOrDefaultAsync(c => c.Id == id);

        //     return model;
        // }

         public async Task<Clinic> ClinicGetByIdAsync(int id)
        {
            var model = await _clinicRepository.ClinicGetByIdWithDoctor(id);

            return model;
        }

        public Task<CreateClinicResponse> CreateClinicAsync(CreateClinicRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateClinicAsync(UpdateClinicRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
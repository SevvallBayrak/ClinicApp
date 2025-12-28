using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClinicApp.Application.Repositories;
using ClinicApp.Domain.Entities;
using ClinicApp.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.Persistence.Repositories
{
    public class ClinicRepository : GenericRepository<Clinic>, IClinicRepository
    {
        private readonly ClinicAppDbContext _context;
        public ClinicRepository(ClinicAppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Clinic> ClinicGetByIdWithDoctor(int id)
        {
            var model = await _context.Clinics
                   .Include(c => c.Doctors)
                   .FirstOrDefaultAsync(c => c.Id == id);

            return model;
        }
    }
}
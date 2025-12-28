using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClinicApp.Application.Interfaces;
using ClinicApp.Domain.Entities;

namespace ClinicApp.Application.Repositories
{
    public interface IClinicRepository : IGenericRepository<Clinic>
    {
         Task<Clinic> ClinicGetByIdWithDoctor(int id);

    }
}
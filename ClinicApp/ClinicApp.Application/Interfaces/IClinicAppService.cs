using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClinicApp.Application.DTOs.Clinics;
using ClinicApp.Domain.Entities;

namespace ClinicApp.Application.Interfaces
{
    public interface IClinicAppService
    {
        Task<CreateClinicResponse> CreateClinicAsync(CreateClinicRequest request);
        Task<bool> UpdateClinicAsync(UpdateClinicRequest request);
        Task<Clinic> ClinicGetByIdAsync(int id);
        Task<bool> DeleteAsync(int id);
    }   
}
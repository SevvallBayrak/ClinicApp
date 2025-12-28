using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ClinicApp.Application.DTOs.Clinics
{
    public class CreateClinicResponse
    {
        public int Id { get; set; }
        public string ClinicName { get; set; } = default!;
        public string? City { get; set; } = default!;
        public string? Country { get; set; } = default!;
        public string? Phone { get; set; }= default!;
        public string Email { get; set; } = default!;
        public string RegistrationCodePrefix { get; set; } = default!;
        public bool IsActive { get; set; } = default!;
    }
}
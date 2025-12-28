using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClinicApp.Domain.Entities;

namespace ClinicApp.Application.DTOs.Doctors
{
    public class CreateDoctorRequest
    {
        public string FirstName { get; set; }= default!;
        public string LastName { get; set; }= default!;
        public string Email { get; set; }= default!;
        public string Phone { get; set; }= default!;
        public bool IsActive { get; set; }= default!;
        public int ClinicId { get; set; } = default!;
    }
}
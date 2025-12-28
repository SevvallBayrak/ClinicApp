using Microsoft.AspNetCore.Mvc;
using ClinicApp.Application.Interfaces;
using ClinicApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using ClinicApp.Application.DTOs.Doctors;

namespace ClinicApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly IGenericRepository<Doctor> _doctorRepository;
        public DoctorController(IGenericRepository<Doctor> repository)
        {
            _doctorRepository = repository;
        }
        [HttpGet]
        public async Task<ActionResult<List<Doctor>>> GetAll()
        {
            var query = await _doctorRepository.GetAllAsync(tracking: false);
            var list = await query.ToListAsync();
            return Ok(list);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Doctor>> GetById(int id)
        {
            var model = await _doctorRepository.GetByIdAsync(id);
            if(model ==null) return NotFound("Doktor bulunamadı.");
            return Ok(model);
        }
        [HttpPost]
        public async Task<ActionResult> Create(CreateDoctorRequest request)
        {
            await _doctorRepository.AddAsync(new Doctor()
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Phone = request.Phone,
                ClinicId = request.ClinicId
            });
            await _doctorRepository.SaveAsync();
            return Ok("Doktor başarıyla oluşturuldu.");
        }
        [HttpPut]
        public async Task<ActionResult> Update(Doctor doctor)
        {
            _doctorRepository.Update(doctor);
            await _doctorRepository.SaveAsync();
            return Ok("Doktor güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _doctorRepository.RemoveAsync(id);
            if(!result) return NotFound("Doktor bulunamadı.");
            await _doctorRepository.SaveAsync();
            return Ok("Doktor silindi.");
        }
    }
}
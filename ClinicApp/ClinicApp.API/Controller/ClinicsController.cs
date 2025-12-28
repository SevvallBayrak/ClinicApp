using Microsoft.AspNetCore.Mvc;
using ClinicApp.Application.Interfaces;
using ClinicApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using ClinicApp.Application.DTOs.Clinics;

namespace ClinicApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicsController : ControllerBase
    {
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IClinicAppService _clinicAppService;
        public ClinicsController(IGenericRepository<Clinic> repository, IClinicAppService clinicAppService)
        {
            _clinicRepository = repository;
            _clinicAppService = clinicAppService;
        }
        [HttpGet]
        public async Task<ActionResult<List<Clinic>>> GetAll()
        {
            var query = await _clinicRepository.GetAllAsync(tracking: false);
            var list = await query.ToListAsync();
            return Ok(list);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Clinic>> GetById(int id)
        {
            // var model = await _clinicRepository.GetByIdAsync(id);
            var model = await _clinicAppService.ClinicGetByIdAsync(id);
            if(model==null) return NotFound("Klinik bulunamadı.");
            return Ok(model);
        }
        [HttpPost]
        public async Task<ActionResult> Create(CreateClinicRequest request)
        {
            await _clinicRepository.AddAsync(new Clinic()
            {
                ClinicName = request.ClinicName,
                City = request.City,
                Country = request.Country,
                Phone = request.Phone,
                Email = request.Email,
                RegistrationCodePrefix = request.RegistrationCodePrefix
            });
            await _clinicRepository.SaveAsync();
            return Ok("Klinik başarıyla oluşturuldu.");
        }
        [HttpPut]
        public async Task<ActionResult>  Update(Clinic clinic)
        {
            _clinicRepository.Update(clinic);
            await _clinicRepository.SaveAsync();
            return Ok("Klinik güncellendi.");
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _clinicRepository.RemoveAsync(id);
            if(!result) return NotFound("Klinik bulunamadı.");
            await _clinicRepository.SaveAsync();
            return Ok("Klinik silindi.");
        }

    }
}
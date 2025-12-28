using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using ClinicApp.Application.DTOs.PatientPhotos;
using ClinicApp.Application.Interfaces;
using ClinicApp.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ClinicApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientPhotoController : ControllerBase
    {
        private readonly IGenericRepository<PatientPhoto> _patientPhotoRepository;
        public PatientPhotoController(IGenericRepository<PatientPhoto> repository)
        {
            _patientPhotoRepository = repository;
        }
        [HttpGet]
        public async Task<ActionResult<List<PatientPhoto>>> GetAll()
        {
            var query = await _patientPhotoRepository.GetAllAsync(tracking: false);
            var list = await query.ToListAsync();
            return Ok(list);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<PatientPhoto>> GetById(int id)
        {
            var model = await _patientPhotoRepository.GetByIdAsync(id);
            if(model == null) return NotFound("Fotoğraf bulunamadı");
            return Ok(model);
        }
        [HttpPost]
        public async Task<ActionResult> Create(CreatePatientPhotoRequest request)
        {
            await _patientPhotoRepository.AddAsync(new PatientPhoto()
            {
                ApprovalDate = request.ApprovalDate,
                ApprovedByDoctorId = request.ApprovedByDoctorId,
                DaysAfterSurgery = request.DaysAfterSurgery,
                IsApproved = request.IsApproved,
                PhotoDate = request.PhotoDate,
                PhotoType = request.PhotoType,
                PhotoUrl = request.PhotoUrl
            });
            await _patientPhotoRepository.SaveAsync();
            return Ok("Fotoğraf başarıyla oluşturuldu");
        }
        [HttpPut]
        public async Task<ActionResult> Update(PatientPhoto patientPhoto)
        {
            _patientPhotoRepository.Update(patientPhoto);
            await _patientPhotoRepository.SaveAsync();
            return Ok("Fotoğraf güncellendi");
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _patientPhotoRepository.RemoveAsync(id);
            if(!result) return NotFound("Fotoğraf bulunamadı.");
            await _patientPhotoRepository.SaveAsync();
            return Ok("Doktor silindi.");
        }
    }
}
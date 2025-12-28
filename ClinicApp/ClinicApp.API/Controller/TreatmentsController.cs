using System.Formats.Asn1;
using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using ClinicApp.Application.DTOs.Treatments;
using ClinicApp.Application.Interfaces;
using ClinicApp.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

[ApiController]
[Route("api/[controller]")]
public class TreatmentsController : ControllerBase
{
    private readonly IGenericRepository<Treatment> _treatmentRepository;

    public TreatmentsController(IGenericRepository<Treatment> repository)
    {
        _treatmentRepository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<List<Treatment>>> GetAll()
        {
            var query = await _treatmentRepository.GetAllAsync(tracking: false);
            var list = await query.ToListAsync();
            return Ok(list);
        }
    [HttpGet("{id}")]
        public async Task<ActionResult<Treatment>> GetById(int id)
    {
        var model = await _treatmentRepository.GetByIdAsync(id);
        if(model == null) return NotFound("Tedavi kaydı bulunamadı.");
        return Ok(model);
    }
    [HttpPost]
    public async Task<ActionResult> Create(CreateTreatmentRequest request)
    {
        await _treatmentRepository.AddAsync(new Treatment()
        {
            Area = request.Area,
            CompletedAt = request.CompletedAt,
            CompletionPercentage = request.CompletionPercentage,
            GraftCount = request.GraftCount,
            Notes = request.Notes,
            Status = request.Status,
            SurgeryDate = request.SurgeryDate,
            Technique = request.Technique
        });
        await _treatmentRepository.SaveAsync();
        return Ok("Tedavi kaydı Başarıyla oluştuurldu");
    }
    [HttpPut]
    public async Task<ActionResult> Update(Treatment treatment)
    {
        _treatmentRepository.Update(treatment);
        await _treatmentRepository.SaveAsync();
        return Ok("Tedavi kaydı başarıyla güncellendi");
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _treatmentRepository.RemoveAsync(id);
        if(!result) return NotFound("Tedavi kaydı bulunamadı");
        await _treatmentRepository.SaveAsync();
        return Ok("Tedavi kaydı silindi.");
    }
}
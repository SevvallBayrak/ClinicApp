using ClinicApp.Application.DTOs.Milestones;
using ClinicApp.Application.DTOs.MilestoneTemplates;
using ClinicApp.Application.Interfaces;
using ClinicApp.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MilestoneTemplateController : ControllerBase
    {
        private readonly IGenericRepository<MilestoneTemplate> _milstoneTemplateRepository;
        public MilestoneTemplateController(IGenericRepository<MilestoneTemplate> repository)
        {
            _milstoneTemplateRepository = repository;
        }
        [HttpGet]
        public async Task<ActionResult<List<MilestoneTemplate>>> GetAll()
        {
            var query = await _milstoneTemplateRepository.GetAllAsync(tracking: false);
            var list = await query.ToListAsync();
            return Ok(list);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<MilestoneTemplate>> GetById(int id)
        {
            var model = await _milstoneTemplateRepository.GetByIdAsync(id);
            if(model == null) return NotFound("Görev şablonu bulunamadı");
            return Ok(model);
        }
        [HttpPost]
        public async Task<ActionResult> Create(CreateMilestoneTemplateRequest request)
        {
            await _milstoneTemplateRepository.AddAsync(new MilestoneTemplate()
            {
                DaysFromSurgery = request.DaysFromSurgery,
                Description = request.Description,
                ImageUrl = request.ImageUrl,
                Title = request.Title,
                PointsReward = request.PointsReward
            });
            await _milstoneTemplateRepository.SaveAsync();
            return Ok("Görev şablonu başarıyla oluşturuldu.");
        }
        [HttpPut]
        public async Task<ActionResult> Update(MilestoneTemplate milestoneTemplate)
        {
            _milstoneTemplateRepository.Update(milestoneTemplate);
            await _milstoneTemplateRepository.SaveAsync();
            return Ok("Görev şablonu başarıyla güncellendi");
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _milstoneTemplateRepository.RemoveAsync(id);
            if(!result) return NotFound("Görev şablonu bulunamadı.");
            await _milstoneTemplateRepository.SaveAsync();
            return Ok("Görev şablonu silindi.");
        }
    }

    public class CreateMilestoneTemplatesRequest
    {
    }
}
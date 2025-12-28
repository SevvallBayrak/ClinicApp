using ClinicApp.Application.DTOs.Milestones;
using ClinicApp.Application.Interfaces;
using ClinicApp.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class MilstoneController : ControllerBase
    {
        private readonly IGenericRepository<Milestone> _milstoneRepository;
        public MilstoneController(IGenericRepository<Milestone> repository)
        {
            _milstoneRepository = repository;
        }
        [HttpGet]
        public async Task<ActionResult<List<Milestone>>> GetAll()
        {
            var query = await _milstoneRepository.GetAllAsync(tracking: false);
            var list = await query.ToListAsync();
            return Ok(list);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Milestone>> GetById(int id)
        {
            var model = await _milstoneRepository.GetByIdAsync(id);
            if(model == null) return NotFound("Hasta görevleri bulunamadı.");
            return Ok(model);
        }
        [HttpPost]
        public async Task<ActionResult> Create(CreateMilestoneRequest request)
        {
            await _milstoneRepository.AddAsync(new Milestone()
            {
                DaysFromSurgery = request.DaysFromSurgery,
                Description = request.Description,
                ImageUrl = request.ImageUrl,
                NotificationSent = request.NotificationSent,
                PointsReward = request.PointsReward,
                Title = request.Title,
                CompletedAt = request.CompletedAt
            });
            await _milstoneRepository.SaveAsync();
            return Ok("Hasta görevleri başarıyla oluşturuldu.");
        }
        [HttpPut]
        public async Task<ActionResult> Update(Milestone milstone)
        {
            _milstoneRepository.Update(milstone);
            await _milstoneRepository.SaveAsync();
            return Ok("Hasta görevleri güncellendi.");
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _milstoneRepository.RemoveAsync(id);
            if(!result) return NotFound("Hasta görevleri bulunamadı");
            await _milstoneRepository.SaveAsync();
            return Ok("Hasta görevleri silindi.");
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using ClinicApp.Application.Interfaces;
using ClinicApp.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using ClinicApp.Persistence.Repositories;
using ClinicApp.Application.DTOs.Users;

namespace ClinicApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationUserController : ControllerBase
    {
        private readonly IGenericRepository<ApplicationUser> _appUserRepository;

        public ApplicationUserController(IGenericRepository<ApplicationUser> repository)
        {
            _appUserRepository = repository;
        }
        [HttpGet]
        public async Task<ActionResult<List<ApplicationUser>>> GetAll()
        {
            var query = await _appUserRepository.GetAllAsync(tracking: false);
            var list = await query.ToListAsync();
            return Ok(list);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ApplicationUser>> GetById(int id)
        {
            var model = await _appUserRepository.GetByIdAsync(id);
            if (model == null) return NotFound("Kullanıcı bulunamadı.");
            return Ok(model);
        }
        [HttpPost]
        public async Task<ActionResult> Create(CreateUserRequest request)
        {
            await _appUserRepository.AddAsync(new ApplicationUser()
            {
                FirstName=request.FirstName,
                LastName=request.LastName,
                Email = request.Email,
                Phone = request.Phone,
                PasswordHash = request.Password,

            });
            await _appUserRepository.SaveAsync();
            return Ok("Kullanıcı Başarıyla oluşturuldu");
        }
        [HttpPut]
        public async Task<ActionResult> Update(ApplicationUser applicationUser)
        {
            _appUserRepository.Update(applicationUser);
            await _appUserRepository.SaveAsync();
            return Ok("Kullanıcı Güncellendi");
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _appUserRepository.RemoveAsync(id);
            if (!result) return NotFound("Kullanıcı bulunamadı.");
            await _appUserRepository.SaveAsync();
            return Ok("Kullanıcı silindi.");
        }
    }
}
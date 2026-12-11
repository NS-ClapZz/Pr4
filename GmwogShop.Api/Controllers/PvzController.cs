using GmwogShop.Api.Data;
using GmwogShop.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GmwogShop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PvzController : ControllerBase
    {
        private readonly ShopDbContext _db;

        public PvzController(ShopDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<PvzDto>>> GetAll([FromQuery] bool includeInactive = false)
        {
            var query = _db.PvzPoints.AsQueryable();
            if (!includeInactive || !User.IsInRole("Admin"))
                query = query.Where(p => p.IsActive);

            var list = await query
                .OrderBy(p => p.City)
                .ThenBy(p => p.Address)
                .Select(p => new PvzDto
                {
                    PvzId = p.PvzId,
                    City = p.City,
                    Address = p.Address,
                    Schedule = p.Schedule,
                    IsActive = p.IsActive
                })
                .ToListAsync();
            return Ok(list);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<PvzDto>> Create([FromBody] SavePvzRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.City) || string.IsNullOrWhiteSpace(req.Address))
                return BadRequest("Укажите город и адрес ПВЗ.");

            var pvz = new PvzPoint
            {
                City = req.City.Trim(),
                Address = req.Address.Trim(),
                Schedule = string.IsNullOrWhiteSpace(req.Schedule) ? "09:00 - 21:00" : req.Schedule.Trim(),
                IsActive = req.IsActive
            };
            _db.PvzPoints.Add(pvz);
            await _db.SaveChangesAsync();

            return Ok(new PvzDto
            {
                PvzId = pvz.PvzId,
                City = pvz.City,
                Address = pvz.Address,
                Schedule = pvz.Schedule,
                IsActive = pvz.IsActive
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<PvzDto>> Update(int id, [FromBody] SavePvzRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.City) || string.IsNullOrWhiteSpace(req.Address))
                return BadRequest("Укажите город и адрес ПВЗ.");

            var pvz = await _db.PvzPoints.FindAsync(id);
            if (pvz == null) return NotFound("ПВЗ не найден.");

            pvz.City = req.City.Trim();
            pvz.Address = req.Address.Trim();
            pvz.Schedule = string.IsNullOrWhiteSpace(req.Schedule) ? "09:00 - 21:00" : req.Schedule.Trim();
            pvz.IsActive = req.IsActive;
            await _db.SaveChangesAsync();

            return Ok(new PvzDto
            {
                PvzId = pvz.PvzId,
                City = pvz.City,
                Address = pvz.Address,
                Schedule = pvz.Schedule,
                IsActive = pvz.IsActive
            });
        }
    }
}

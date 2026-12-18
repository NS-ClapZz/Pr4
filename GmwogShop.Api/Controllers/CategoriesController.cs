using GmwogShop.Api.Data;
using GmwogShop.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GmwogShop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ShopDbContext _db;

        public CategoriesController(ShopDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>> GetAll()
        {
            var list = await _db.GoodsCategories
                .OrderBy(c => c.Title)
                .Select(c => new CategoryDto
                {
                    CategoryId = c.CategoryId,
                    Title = c.Title
                })
                .ToListAsync();
            return Ok(list);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<CategoryDto>> Create([FromBody] SaveCategoryRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Title))
                return BadRequest("Введите название категории.");

            var title = req.Title.Trim();
            if (await _db.GoodsCategories.AnyAsync(c => c.Title == title))
                return Conflict("Такая категория уже существует.");

            var cat = new GoodsCategory { Title = title };
            _db.GoodsCategories.Add(cat);
            await _db.SaveChangesAsync();

            return Ok(new CategoryDto { CategoryId = cat.CategoryId, Title = cat.Title });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<CategoryDto>> Update(int id, [FromBody] SaveCategoryRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Title))
                return BadRequest("Введите название категории.");

            var cat = await _db.GoodsCategories.FindAsync(id);
            if (cat == null) return NotFound("Категория не найдена.");

            var title = req.Title.Trim();
            if (await _db.GoodsCategories.AnyAsync(c => c.Title == title && c.CategoryId != id))
                return Conflict("Такая категория уже существует.");

            cat.Title = title;
            await _db.SaveChangesAsync();
            return Ok(new CategoryDto { CategoryId = cat.CategoryId, Title = cat.Title });
        }
    }
}

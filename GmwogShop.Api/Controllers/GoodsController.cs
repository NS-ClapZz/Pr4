using GmwogShop.Api.Data;
using GmwogShop.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GmwogShop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GoodsController : ControllerBase
    {
        private readonly ShopDbContext _db;

        public GoodsController(ShopDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<GoodDto>>> GetAll(
            [FromQuery] string search = null,
            [FromQuery] int? categoryId = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null,
            [FromQuery] bool includeInactive = false)
        {
            var query = _db.Goods
                .Include(g => g.Category)
                .Include(g => g.Reviews)
                .AsQueryable();

            if (!includeInactive || !User.IsInRole("Admin"))
                query = query.Where(g => g.IsActive);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(g => g.Title.Contains(term));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
                query = query.Where(g => g.CategoryId == categoryId.Value);

            if (minPrice.HasValue)
                query = query.Where(g => g.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(g => g.Price <= maxPrice.Value);

            var list = await query
                .OrderBy(g => g.Title)
                .ToListAsync();

            var result = list.Select(MapGood).ToList();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GoodDetailsDto>> GetById(int id)
        {
            var good = await _db.Goods
                .Include(g => g.Category)
                .Include(g => g.Reviews)
                    .ThenInclude(r => r.Account)
                .FirstOrDefaultAsync(g => g.GoodId == id);

            if (good == null)
                return NotFound("Товар не найден.");

            if (!good.IsActive && !User.IsInRole("Admin"))
                return NotFound("Товар не найден.");

            var details = new GoodDetailsDto
            {
                Good = MapGood(good),
                Reviews = good.Reviews
                    .OrderByDescending(r => r.CreatedDate)
                    .Select(r => new ReviewDto
                    {
                        ReviewId = r.ReviewId,
                        GoodId = r.GoodId,
                        GoodTitle = good.Title,
                        AccountId = r.AccountId,
                        AuthorLogin = r.Account != null ? r.Account.Login : "",
                        Score = r.Score,
                        ReviewText = r.ReviewText,
                        CreatedDate = r.CreatedDate
                    })
                    .ToList()
            };

            return Ok(details);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<GoodDto>> Create([FromBody] SaveGoodRequest req)
        {
            var err = ValidateGood(req);
            if (err != null) return BadRequest(err);

            var catExists = await _db.GoodsCategories.AnyAsync(c => c.CategoryId == req.CategoryId);
            if (!catExists) return BadRequest("Категория не найдена.");

            var good = new Good
            {
                CategoryId = req.CategoryId,
                Title = req.Title.Trim(),
                Price = req.Price,
                Description = req.Description?.Trim(),
                PhotoFile = string.IsNullOrWhiteSpace(req.PhotoFile) ? "mug.jpg" : req.PhotoFile.Trim(),
                StockQty = req.StockQty,
                PackQty = req.PackQty,
                IsActive = req.IsActive
            };

            _db.Goods.Add(good);
            await _db.SaveChangesAsync();

            await _db.Entry(good).Reference(g => g.Category).LoadAsync();
            return Ok(MapGood(good));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<GoodDto>> Update(int id, [FromBody] SaveGoodRequest req)
        {
            var err = ValidateGood(req);
            if (err != null) return BadRequest(err);

            var good = await _db.Goods
                .Include(g => g.Reviews)
                .FirstOrDefaultAsync(g => g.GoodId == id);
            if (good == null) return NotFound("Товар не найден.");

            var catExists = await _db.GoodsCategories.AnyAsync(c => c.CategoryId == req.CategoryId);
            if (!catExists) return BadRequest("Категория не найдена.");

            good.CategoryId = req.CategoryId;
            good.Title = req.Title.Trim();
            good.Price = req.Price;
            good.Description = req.Description?.Trim();
            good.PhotoFile = string.IsNullOrWhiteSpace(req.PhotoFile) ? good.PhotoFile : req.PhotoFile.Trim();
            good.StockQty = req.StockQty;
            good.PackQty = req.PackQty;
            good.IsActive = req.IsActive;

            await _db.SaveChangesAsync();
            await _db.Entry(good).Reference(g => g.Category).LoadAsync();
            return Ok(MapGood(good));
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}/stock")]
        public async Task<IActionResult> UpdateStock(int id, [FromBody] StockUpdateRequest req)
        {
            if (req.StockQty < 0) return BadRequest("Остаток не может быть отрицательным.");

            var good = await _db.Goods.FindAsync(id);
            if (good == null) return NotFound("Товар не найден.");

            good.StockQty = req.StockQty;
            await _db.SaveChangesAsync();
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}/active")]
        public async Task<IActionResult> UpdateActive(int id, [FromBody] ActiveUpdateRequest req)
        {
            var good = await _db.Goods.FindAsync(id);
            if (good == null) return NotFound("Товар не найден.");

            good.IsActive = req.IsActive;
            await _db.SaveChangesAsync();
            return Ok();
        }

        private string ValidateGood(SaveGoodRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Title))
                return "Введите название товара.";
            if (req.Price < 0)
                return "Цена не может быть отрицательной.";
            if (req.StockQty < 0)
                return "Остаток не может быть отрицательным.";
            if (req.PackQty.HasValue && req.PackQty.Value <= 0)
                return "Количество в упаковке должно быть больше нуля.";
            return null;
        }

        private static GoodDto MapGood(Good g)
        {
            var count = g.Reviews != null ? g.Reviews.Count : 0;
            var avg = count > 0 ? Math.Round(g.Reviews.Average(r => r.Score), 1) : 0;

            return new GoodDto
            {
                GoodId = g.GoodId,
                CategoryId = g.CategoryId,
                CategoryTitle = g.Category != null ? g.Category.Title : "",
                Title = g.Title,
                Price = g.Price,
                Description = g.Description,
                PhotoFile = g.PhotoFile,
                StockQty = g.StockQty,
                PackQty = g.PackQty,
                IsActive = g.IsActive,
                AvgScore = avg,
                ReviewCount = count
            };
        }
    }
}

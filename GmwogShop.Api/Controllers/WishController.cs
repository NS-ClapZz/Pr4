using System.Security.Claims;
using GmwogShop.Api.Data;
using GmwogShop.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GmwogShop.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class WishController : ControllerBase
    {
        private readonly ShopDbContext _db;

        public WishController(ShopDbContext db)
        {
            _db = db;
        }

        private int CurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        [HttpGet]
        public async Task<ActionResult<List<WishItemDto>>> GetAll()
        {
            var userId = CurrentUserId();
            var list = await _db.WishItems
                .Include(w => w.Good)
                .Where(w => w.AccountId == userId)
                .OrderByDescending(w => w.AddedDate)
                .Select(w => new WishItemDto
                {
                    WishItemId = w.WishItemId,
                    GoodId = w.GoodId,
                    Title = w.Good.Title,
                    PhotoFile = w.Good.PhotoFile,
                    Price = w.Good.Price,
                    StockQty = w.Good.StockQty,
                    IsActive = w.Good.IsActive,
                    AddedDate = w.AddedDate
                })
                .ToListAsync();
            return Ok(list);
        }

        [HttpPost("{goodId}")]
        public async Task<IActionResult> Add(int goodId)
        {
            var userId = CurrentUserId();
            var good = await _db.Goods.FindAsync(goodId);
            if (good == null) return NotFound("Товар не найден.");

            bool exists = await _db.WishItems.AnyAsync(w => w.AccountId == userId && w.GoodId == goodId);
            if (exists) return Ok();

            _db.WishItems.Add(new WishItem
            {
                AccountId = userId,
                GoodId = goodId,
                AddedDate = DateTime.Now
            });
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{goodId}")]
        public async Task<IActionResult> Remove(int goodId)
        {
            var userId = CurrentUserId();
            var item = await _db.WishItems
                .FirstOrDefaultAsync(w => w.AccountId == userId && w.GoodId == goodId);
            if (item == null) return NotFound();

            _db.WishItems.Remove(item);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}

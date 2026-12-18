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
    public class CartController : ControllerBase
    {
        private readonly ShopDbContext _db;

        public CartController(ShopDbContext db)
        {
            _db = db;
        }

        private int CurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        [HttpGet]
        public async Task<ActionResult<List<CartItemDto>>> GetCart()
        {
            var userId = CurrentUserId();
            var items = await _db.BasketItems
                .Include(b => b.Good)
                .Where(b => b.AccountId == userId)
                .Select(b => new CartItemDto
                {
                    BasketItemId = b.BasketItemId,
                    GoodId = b.GoodId,
                    Title = b.Good.Title,
                    PhotoFile = b.Good.PhotoFile,
                    Price = b.Good.Price,
                    Qty = b.Qty,
                    StockQty = b.Good.StockQty,
                    IsActive = b.Good.IsActive
                })
                .ToListAsync();
            return Ok(items);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AddCartRequest req)
        {
            if (req == null || req.Qty <= 0)
                return BadRequest("Количество должно быть больше нуля.");

            var userId = CurrentUserId();
            var good = await _db.Goods.FindAsync(req.GoodId);
            if (good == null || !good.IsActive)
                return BadRequest("Товар недоступен для покупки.");

            if (good.StockQty <= 0)
                return BadRequest("Товара нет в наличии.");

            var existing = await _db.BasketItems
                .FirstOrDefaultAsync(b => b.AccountId == userId && b.GoodId == req.GoodId);

            if (existing == null)
            {
                if (req.Qty > good.StockQty)
                    return BadRequest("Недостаточно товара на складе.");

                _db.BasketItems.Add(new BasketItem
                {
                    AccountId = userId,
                    GoodId = req.GoodId,
                    Qty = req.Qty
                });
            }
            else
            {
                if (existing.Qty + req.Qty > good.StockQty)
                    return BadRequest("Недостаточно товара на складе.");

                existing.Qty += req.Qty;
            }

            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("{basketItemId}")]
        public async Task<IActionResult> UpdateQty(int basketItemId, [FromBody] UpdateCartQtyRequest req)
        {
            var userId = CurrentUserId();
            var item = await _db.BasketItems
                .Include(b => b.Good)
                .FirstOrDefaultAsync(b => b.BasketItemId == basketItemId && b.AccountId == userId);

            if (item == null) return NotFound("Позиция не найдена.");

            if (req.Qty <= 0)
                return BadRequest("Количество должно быть больше нуля.");

            if (req.Qty > item.Good.StockQty)
                return BadRequest("На складе осталось только " + item.Good.StockQty + " шт.");

            item.Qty = req.Qty;
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{basketItemId}")]
        public async Task<IActionResult> Remove(int basketItemId)
        {
            var userId = CurrentUserId();
            var item = await _db.BasketItems
                .FirstOrDefaultAsync(b => b.BasketItemId == basketItemId && b.AccountId == userId);

            if (item == null) return NotFound("Позиция не найдена.");

            _db.BasketItems.Remove(item);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}

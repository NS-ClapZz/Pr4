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
    public class OrdersController : ControllerBase
    {
        private const decimal DeliveryMinSum = 600m;
        private readonly ShopDbContext _db;

        public OrdersController(ShopDbContext db)
        {
            _db = db;
        }

        private int CurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        [HttpGet("my")]
        public async Task<ActionResult<List<OrderDto>>> GetMyOrders([FromQuery] string sort = "desc")
        {
            var userId = CurrentUserId();
            var query = _db.CustomerOrders
                .Include(o => o.Account)
                .Include(o => o.ShippingType)
                .Include(o => o.Pvz)
                .Include(o => o.State)
                .Include(o => o.Positions)
                    .ThenInclude(p => p.Good)
                .Where(o => o.AccountId == userId);

            query = sort == "asc"
                ? query.OrderBy(o => o.CreatedDate)
                : query.OrderByDescending(o => o.CreatedDate);

            var orders = await query.ToListAsync();
            return Ok(orders.Select(MapOrder).ToList());
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("all")]
        public async Task<ActionResult<List<OrderDto>>> GetAllOrders()
        {
            var orders = await _db.CustomerOrders
                .Include(o => o.Account)
                .Include(o => o.ShippingType)
                .Include(o => o.Pvz)
                .Include(o => o.State)
                .Include(o => o.Positions)
                    .ThenInclude(p => p.Good)
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();
            return Ok(orders.Select(MapOrder).ToList());
        }

        [HttpGet("states")]
        public async Task<ActionResult<List<OrderStateDto>>> GetStates()
        {
            var list = await _db.OrderStates
                .OrderBy(s => s.StateId)
                .Select(s => new OrderStateDto { StateId = s.StateId, Title = s.Title })
                .ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] CreateOrderRequest req)
        {
            if (req == null)
                return BadRequest("Пустой запрос.");

            if (req.ShippingTypeId != 1 && req.ShippingTypeId != 2)
                return BadRequest("Неверный способ получения.");

            var userId = CurrentUserId();

            using var tx = await _db.Database.BeginTransactionAsync();

            var lines = new List<(Good Good, int Qty)>();
            List<BasketItem> basketToClear = null;

            if (req.SingleGoodId.HasValue)
            {
                if (req.SingleQty <= 0)
                    return BadRequest("Количество должно быть больше нуля.");
                var qty = req.SingleQty;
                var good = await _db.Goods.FindAsync(req.SingleGoodId.Value);
                if (good == null || !good.IsActive)
                    return BadRequest("Товар недоступен для покупки.");
                if (good.StockQty < qty)
                    return BadRequest("Недостаточно товара на складе.");
                lines.Add((good, qty));
            }
            else
            {
                basketToClear = await _db.BasketItems
                    .Include(b => b.Good)
                    .Where(b => b.AccountId == userId)
                    .ToListAsync();

                if (basketToClear.Count == 0)
                    return BadRequest("Корзина пуста.");

                foreach (var item in basketToClear)
                {
                    if (!item.Good.IsActive)
                        return BadRequest("Товар \"" + item.Good.Title + "\" недоступен.");
                    if (item.Good.StockQty < item.Qty)
                        return BadRequest("Недостаточно на складе: " + item.Good.Title);
                    lines.Add((item.Good, item.Qty));
                }
            }

            // Сумма заказа считается по текущим ценам и фиксируется в OrderPositions
            decimal totalSum = lines.Sum(l => l.Good.Price * l.Qty);

            if (req.ShippingTypeId == 2 && totalSum < DeliveryMinSum)
                return BadRequest("Доставка по адресу доступна только при сумме заказа от 600 руб.");

            int? pvzId = null;
            string addressText = null;

            if (req.ShippingTypeId == 1)
            {
                if (!req.PvzId.HasValue)
                    return BadRequest("Выберите пункт выдачи.");
                var pvz = await _db.PvzPoints.FirstOrDefaultAsync(p => p.PvzId == req.PvzId.Value && p.IsActive);
                if (pvz == null)
                    return BadRequest("Выбранный ПВЗ не найден.");
                pvzId = pvz.PvzId;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(req.AddressText))
                    return BadRequest("Укажите адрес доставки.");
                addressText = req.AddressText.Trim();
            }

            var order = new CustomerOrder
            {
                AccountId = userId,
                CreatedDate = DateTime.Now,
                ShippingTypeId = req.ShippingTypeId,
                PvzId = pvzId,
                AddressText = addressText,
                StateId = 1,
                TotalSum = totalSum
            };

            _db.CustomerOrders.Add(order);
            await _db.SaveChangesAsync();

            foreach (var (good, qty) in lines)
            {
                _db.OrderPositions.Add(new OrderPosition
                {
                    OrderId = order.OrderId,
                    GoodId = good.GoodId,
                    Qty = qty,
                    PriceAtOrder = good.Price
                });
                good.StockQty -= qty;
            }

            if (basketToClear != null)
                _db.BasketItems.RemoveRange(basketToClear);

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            var created = await _db.CustomerOrders
                .Include(o => o.Account)
                .Include(o => o.ShippingType)
                .Include(o => o.Pvz)
                .Include(o => o.State)
                .Include(o => o.Positions)
                    .ThenInclude(p => p.Good)
                .FirstAsync(o => o.OrderId == order.OrderId);

            return Ok(MapOrder(created));
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}/state")]
        public async Task<IActionResult> UpdateState(int id, [FromBody] UpdateOrderStateRequest req)
        {
            const int CancelledStateId = 6;

            using var tx = await _db.Database.BeginTransactionAsync();

            var order = await _db.CustomerOrders
                .Include(o => o.Positions)
                    .ThenInclude(p => p.Good)
                .FirstOrDefaultAsync(o => o.OrderId == id);
            if (order == null) return NotFound("Заказ не найден.");

            var stateExists = await _db.OrderStates.AnyAsync(s => s.StateId == req.StateId);
            if (!stateExists) return BadRequest("Статус не найден.");

            if (order.StateId == req.StateId)
                return Ok();

            if (order.StateId == CancelledStateId)
                return BadRequest("Нельзя изменить статус отменённого заказа.");

            if (req.StateId == CancelledStateId)
            {
                foreach (var pos in order.Positions)
                {
                    if (pos.Good != null)
                        pos.Good.StockQty += pos.Qty;
                }
            }

            order.StateId = req.StateId;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return Ok();
        }

        private static OrderDto MapOrder(CustomerOrder o)
        {
            return new OrderDto
            {
                OrderId = o.OrderId,
                AccountId = o.AccountId,
                CustomerLogin = o.Account != null ? o.Account.Login : "",
                CreatedDate = o.CreatedDate,
                ShippingTypeId = o.ShippingTypeId,
                ShippingTypeTitle = o.ShippingType != null ? o.ShippingType.Title : "",
                PvzId = o.PvzId,
                PvzAddress = o.Pvz != null ? o.Pvz.City + ", " + o.Pvz.Address : null,
                AddressText = o.AddressText,
                StateId = o.StateId,
                StateTitle = o.State != null ? o.State.Title : "",
                TotalSum = o.TotalSum,
                Positions = o.Positions.Select(p => new OrderPositionDto
                {
                    GoodId = p.GoodId,
                    GoodTitle = p.Good != null ? p.Good.Title : "",
                    Qty = p.Qty,
                    PriceAtOrder = p.PriceAtOrder
                }).ToList()
            };
        }
    }
}

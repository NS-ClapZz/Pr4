using System.Security.Claims;
using GmwogShop.Api.Data;
using GmwogShop.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GmwogShop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly ShopDbContext _db;

        public ReviewsController(ShopDbContext db)
        {
            _db = db;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("all")]
        public async Task<ActionResult<List<ReviewDto>>> GetAll()
        {
            var list = await _db.GoodsReviews
                .Include(r => r.Account)
                .Include(r => r.Good)
                .OrderByDescending(r => r.CreatedDate)
                .Select(r => new ReviewDto
                {
                    ReviewId = r.ReviewId,
                    GoodId = r.GoodId,
                    GoodTitle = r.Good.Title,
                    AccountId = r.AccountId,
                    AuthorLogin = r.Account.Login,
                    Score = r.Score,
                    ReviewText = r.ReviewText,
                    CreatedDate = r.CreatedDate
                })
                .ToListAsync();
            return Ok(list);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<ReviewDto>> Create([FromBody] CreateReviewRequest req)
        {
            if (req == null || req.Score < 1 || req.Score > 5)
                return BadRequest("Оценка должна быть от 1 до 5.");

            var good = await _db.Goods.FindAsync(req.GoodId);
            if (good == null) return NotFound("Товар не найден.");

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var review = new GoodsReview
            {
                GoodId = req.GoodId,
                AccountId = userId,
                Score = req.Score,
                ReviewText = req.ReviewText?.Trim(),
                CreatedDate = DateTime.Now
            };

            _db.GoodsReviews.Add(review);
            await _db.SaveChangesAsync();

            var user = await _db.Accounts.FindAsync(userId);
            return Ok(new ReviewDto
            {
                ReviewId = review.ReviewId,
                GoodId = review.GoodId,
                GoodTitle = good.Title,
                AccountId = review.AccountId,
                AuthorLogin = user != null ? user.Login : "",
                Score = review.Score,
                ReviewText = review.ReviewText,
                CreatedDate = review.CreatedDate
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _db.GoodsReviews.FindAsync(id);
            if (review == null) return NotFound("Отзыв не найден.");

            _db.GoodsReviews.Remove(review);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}

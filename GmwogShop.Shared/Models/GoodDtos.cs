using System;
using System.Collections.Generic;

namespace GmwogShop.Shared.Models
{
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string Title { get; set; }
    }

    public class GoodDto
    {
        public int GoodId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryTitle { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string PhotoFile { get; set; }
        public int StockQty { get; set; }
        public int? PackQty { get; set; }
        public bool IsActive { get; set; }
        public double AvgScore { get; set; }
        public int ReviewCount { get; set; }
    }

    public class ReviewDto
    {
        public int ReviewId { get; set; }
        public int GoodId { get; set; }
        public string GoodTitle { get; set; }
        public int AccountId { get; set; }
        public string AuthorLogin { get; set; }
        public int Score { get; set; }
        public string ReviewText { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class CreateReviewRequest
    {
        public int GoodId { get; set; }
        public int Score { get; set; }
        public string ReviewText { get; set; }
    }

    public class SaveGoodRequest
    {
        public int CategoryId { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string PhotoFile { get; set; }
        public int StockQty { get; set; }
        public int? PackQty { get; set; }
        public bool IsActive { get; set; }
    }

    public class GoodDetailsDto
    {
        public GoodDto Good { get; set; }
        public List<ReviewDto> Reviews { get; set; } = new List<ReviewDto>();
    }
}

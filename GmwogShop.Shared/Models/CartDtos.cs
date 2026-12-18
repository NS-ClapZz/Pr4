using System;

namespace GmwogShop.Shared.Models
{
    public class CartItemDto
    {
        public int BasketItemId { get; set; }
        public int GoodId { get; set; }
        public string Title { get; set; }
        public string PhotoFile { get; set; }
        public decimal Price { get; set; }
        public int Qty { get; set; }
        public int StockQty { get; set; }
        public bool IsActive { get; set; }
        public decimal LineSum
        {
            get { return Price * Qty; }
        }
    }

    public class AddCartRequest
    {
        public int GoodId { get; set; }
        public int Qty { get; set; }
    }

    public class UpdateCartQtyRequest
    {
        public int Qty { get; set; }
    }

    public class WishItemDto
    {
        public int WishItemId { get; set; }
        public int GoodId { get; set; }
        public string Title { get; set; }
        public string PhotoFile { get; set; }
        public decimal Price { get; set; }
        public int StockQty { get; set; }
        public bool IsActive { get; set; }
        public DateTime AddedDate { get; set; }
    }
}

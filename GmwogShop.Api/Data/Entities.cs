using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GmwogShop.Api.Data
{
    [Table("UserRoles")]
    public class UserRole
    {
        [Key]
        public int RoleId { get; set; }
        public string Title { get; set; }
    }

    [Table("Accounts")]
    public class Account
    {
        [Key]
        public int AccountId { get; set; }
        public string Login { get; set; }
        public string PassHash { get; set; }
        public int RoleId { get; set; }
        public DateTime RegDate { get; set; }

        public UserRole Role { get; set; }
    }

    [Table("GoodsCategories")]
    public class GoodsCategory
    {
        [Key]
        public int CategoryId { get; set; }
        public string Title { get; set; }
    }

    [Table("Goods")]
    public class Good
    {
        [Key]
        public int GoodId { get; set; }
        public int CategoryId { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string PhotoFile { get; set; }
        public int StockQty { get; set; }
        public int? PackQty { get; set; }
        public bool IsActive { get; set; }

        public GoodsCategory Category { get; set; }
        public ICollection<GoodsReview> Reviews { get; set; } = new List<GoodsReview>();
    }

    [Table("PvzPoints")]
    public class PvzPoint
    {
        [Key]
        public int PvzId { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string Schedule { get; set; }
        public bool IsActive { get; set; }
    }

    [Table("ShippingTypes")]
    public class ShippingType
    {
        [Key]
        public int ShippingTypeId { get; set; }
        public string Title { get; set; }
    }

    [Table("OrderStates")]
    public class OrderState
    {
        [Key]
        public int StateId { get; set; }
        public string Title { get; set; }
    }

    [Table("CustomerOrders")]
    public class CustomerOrder
    {
        [Key]
        public int OrderId { get; set; }
        public int AccountId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int ShippingTypeId { get; set; }
        public int? PvzId { get; set; }
        public string AddressText { get; set; }
        public int StateId { get; set; }
        public decimal TotalSum { get; set; }

        public Account Account { get; set; }
        public ShippingType ShippingType { get; set; }
        public PvzPoint Pvz { get; set; }
        public OrderState State { get; set; }
        public ICollection<OrderPosition> Positions { get; set; } = new List<OrderPosition>();
    }

    [Table("OrderPositions")]
    public class OrderPosition
    {
        [Key]
        public int PositionId { get; set; }
        public int OrderId { get; set; }
        public int GoodId { get; set; }
        public int Qty { get; set; }
        public decimal PriceAtOrder { get; set; }

        public CustomerOrder Order { get; set; }
        public Good Good { get; set; }
    }

    [Table("BasketItems")]
    public class BasketItem
    {
        [Key]
        public int BasketItemId { get; set; }
        public int AccountId { get; set; }
        public int GoodId { get; set; }
        public int Qty { get; set; }

        public Account Account { get; set; }
        public Good Good { get; set; }
    }

    [Table("WishItems")]
    public class WishItem
    {
        [Key]
        public int WishItemId { get; set; }
        public int AccountId { get; set; }
        public int GoodId { get; set; }
        public DateTime AddedDate { get; set; }

        public Account Account { get; set; }
        public Good Good { get; set; }
    }

    [Table("GoodsReviews")]
    public class GoodsReview
    {
        [Key]
        public int ReviewId { get; set; }
        public int GoodId { get; set; }
        public int AccountId { get; set; }
        public int Score { get; set; }
        public string ReviewText { get; set; }
        public DateTime CreatedDate { get; set; }

        public Good Good { get; set; }
        public Account Account { get; set; }
    }
}

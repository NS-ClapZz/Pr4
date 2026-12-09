using System;
using System.Collections.Generic;

namespace GmwogShop.Shared.Models
{
    public class PvzDto
    {
        public int PvzId { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string Schedule { get; set; }
        public bool IsActive { get; set; }

        public string FullText
        {
            get { return City + ", " + Address + " (" + Schedule + ")"; }
        }
    }

    public class OrderStateDto
    {
        public int StateId { get; set; }
        public string Title { get; set; }
    }

    public class CreateOrderRequest
    {
        // 1 = Самовывоз, 2 = Доставка
        public int ShippingTypeId { get; set; }
        public int? PvzId { get; set; }
        public string AddressText { get; set; }
        // Если задано, покупается один товар сразу вместо корзины
        public int? SingleGoodId { get; set; }
        public int SingleQty { get; set; }
    }

    public class OrderPositionDto
    {
        public int GoodId { get; set; }
        public string GoodTitle { get; set; }
        public int Qty { get; set; }
        public decimal PriceAtOrder { get; set; }
        public decimal LineSum
        {
            get { return Qty * PriceAtOrder; }
        }
    }

    public class OrderDto
    {
        public int OrderId { get; set; }
        public int AccountId { get; set; }
        public string CustomerLogin { get; set; }
        public DateTime CreatedDate { get; set; }
        public int ShippingTypeId { get; set; }
        public string ShippingTypeTitle { get; set; }
        public int? PvzId { get; set; }
        public string PvzAddress { get; set; }
        public string AddressText { get; set; }
        public int StateId { get; set; }
        public string StateTitle { get; set; }
        public decimal TotalSum { get; set; }
        public List<OrderPositionDto> Positions { get; set; } = new List<OrderPositionDto>();

        public string DestinationText
        {
            get
            {
                if (ShippingTypeId == 1)
                {
                    return "ПВЗ: " + PvzAddress;
                }
                return "Доставка: " + AddressText;
            }
        }
    }

    public class UpdateOrderStateRequest
    {
        public int StateId { get; set; }
    }
}

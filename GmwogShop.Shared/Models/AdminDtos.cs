namespace GmwogShop.Shared.Models
{
    public class SaveCategoryRequest
    {
        public string Title { get; set; }
    }

    public class SavePvzRequest
    {
        public string City { get; set; }
        public string Address { get; set; }
        public string Schedule { get; set; }
        public bool IsActive { get; set; }
    }

    public class StockUpdateRequest
    {
        public int StockQty { get; set; }
    }

    public class ActiveUpdateRequest
    {
        public bool IsActive { get; set; }
    }
}

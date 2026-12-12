using GmwogShop.Api.Helpers;

namespace GmwogShop.Api.Data
{
    public static class DbInitializer
    {
        public static void SeedDefaults(ShopDbContext db)
        {
            if (!db.Accounts.Any(a => a.Login == "admin"))
            {
                db.Accounts.Add(new Account
                {
                    Login = "admin",
                    PassHash = PasswordHelper.Hash("admin", "admin123"),
                    RoleId = 2,
                    RegDate = DateTime.Now.AddDays(-14)
                });
            }

            if (!db.Accounts.Any(a => a.Login == "user"))
            {
                db.Accounts.Add(new Account
                {
                    Login = "user",
                    PassHash = PasswordHelper.Hash("user", "user123"),
                    RoleId = 1,
                    RegDate = DateTime.Now.AddDays(-10)
                });
            }

            db.SaveChanges();

            var userAcc = db.Accounts.First(a => a.Login == "user");
            var adminAcc = db.Accounts.First(a => a.Login == "admin");

            if (!db.GoodsReviews.Any())
            {
                var thermos = db.Goods.FirstOrDefault(g => g.PhotoFile == "thermos.jpg");
                var mug = db.Goods.FirstOrDefault(g => g.PhotoFile == "mug.jpg");
                var mouse = db.Goods.FirstOrDefault(g => g.PhotoFile == "mouse.jpg");
                var cable = db.Goods.FirstOrDefault(g => g.PhotoFile == "usb_cable.jpg");
                var sponges = db.Goods.FirstOrDefault(g => g.PhotoFile == "sponges.jpg");

                if (thermos != null)
                {
                    db.GoodsReviews.Add(new GoodsReview
                    {
                        GoodId = thermos.GoodId,
                        AccountId = userAcc.AccountId,
                        Score = 5,
                        ReviewText = "Нормально держит тепло, брал на учебу.",
                        CreatedDate = DateTime.Now.AddDays(-6)
                    });
                    db.GoodsReviews.Add(new GoodsReview
                    {
                        GoodId = thermos.GoodId,
                        AccountId = adminAcc.AccountId,
                        Score = 4,
                        ReviewText = "Крышка закрывается плотно, не протекает.",
                        CreatedDate = DateTime.Now.AddDays(-4)
                    });
                }

                if (mug != null)
                {
                    db.GoodsReviews.Add(new GoodsReview
                    {
                        GoodId = mug.GoodId,
                        AccountId = userAcc.AccountId,
                        Score = 5,
                        ReviewText = "Обычная белая кружка, пришла без сколов.",
                        CreatedDate = DateTime.Now.AddDays(-5)
                    });
                }

                if (mouse != null)
                {
                    db.GoodsReviews.Add(new GoodsReview
                    {
                        GoodId = mouse.GoodId,
                        AccountId = userAcc.AccountId,
                        Score = 4,
                        ReviewText = "Работает нормально, батарейки в комплекте нет.",
                        CreatedDate = DateTime.Now.AddDays(-3)
                    });
                }

                if (cable != null)
                {
                    db.GoodsReviews.Add(new GoodsReview
                    {
                        GoodId = cable.GoodId,
                        AccountId = userAcc.AccountId,
                        Score = 3,
                        ReviewText = "Заряжает, но провод жестковат.",
                        CreatedDate = DateTime.Now.AddDays(-2)
                    });
                }

                if (sponges != null)
                {
                    db.GoodsReviews.Add(new GoodsReview
                    {
                        GoodId = sponges.GoodId,
                        AccountId = adminAcc.AccountId,
                        Score = 5,
                        ReviewText = "За свою цену хороший набор.",
                        CreatedDate = DateTime.Now.AddDays(-1)
                    });
                }

                db.SaveChanges();
            }

            if (!db.CustomerOrders.Any())
            {
                var thermos = db.Goods.FirstOrDefault(g => g.PhotoFile == "thermos.jpg");
                var sponges = db.Goods.FirstOrDefault(g => g.PhotoFile == "sponges.jpg");
                var pvz = db.PvzPoints.FirstOrDefault();

                if (thermos != null && pvz != null)
                {
                    var order1 = new CustomerOrder
                    {
                        AccountId = userAcc.AccountId,
                        CreatedDate = DateTime.Now.AddDays(-5),
                        ShippingTypeId = 2,
                        AddressText = "г. Москва, ул. Вавилова, д. 18, кв. 44",
                        StateId = 5,
                        TotalSum = 890.00m
                    };
                    db.CustomerOrders.Add(order1);
                    db.SaveChanges();

                    db.OrderPositions.Add(new OrderPosition
                    {
                        OrderId = order1.OrderId,
                        GoodId = thermos.GoodId,
                        Qty = 1,
                        PriceAtOrder = 890.00m
                    });
                    db.SaveChanges();
                }

                if (sponges != null && pvz != null)
                {
                    var order2 = new CustomerOrder
                    {
                        AccountId = userAcc.AccountId,
                        CreatedDate = DateTime.Now.AddDays(-1),
                        ShippingTypeId = 1,
                        PvzId = pvz.PvzId,
                        StateId = 2,
                        TotalSum = 298.00m
                    };
                    db.CustomerOrders.Add(order2);
                    db.SaveChanges();

                    db.OrderPositions.Add(new OrderPosition
                    {
                        OrderId = order2.OrderId,
                        GoodId = sponges.GoodId,
                        Qty = 2,
                        PriceAtOrder = 149.00m
                    });
                    db.SaveChanges();
                }
            }
        }
    }
}

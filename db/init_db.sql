USE [master]
GO
/****** Object:  Database [GmwogShopDb]    Script Date: 18.12.2026 23:32:20 ******/
CREATE DATABASE [GmwogShopDb]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'GmwogShopDb', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\DATA\GmwogShopDb.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'GmwogShopDb_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\DATA\GmwogShopDb_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [GmwogShopDb] SET COMPATIBILITY_LEVEL = 170
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [GmwogShopDb].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [GmwogShopDb] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [GmwogShopDb] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [GmwogShopDb] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [GmwogShopDb] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [GmwogShopDb] SET ARITHABORT OFF 
GO
ALTER DATABASE [GmwogShopDb] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [GmwogShopDb] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [GmwogShopDb] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [GmwogShopDb] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [GmwogShopDb] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [GmwogShopDb] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [GmwogShopDb] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [GmwogShopDb] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [GmwogShopDb] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [GmwogShopDb] SET  ENABLE_BROKER 
GO
ALTER DATABASE [GmwogShopDb] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [GmwogShopDb] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [GmwogShopDb] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [GmwogShopDb] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [GmwogShopDb] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [GmwogShopDb] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [GmwogShopDb] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [GmwogShopDb] SET RECOVERY FULL 
GO
ALTER DATABASE [GmwogShopDb] SET  MULTI_USER 
GO
ALTER DATABASE [GmwogShopDb] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [GmwogShopDb] SET DB_CHAINING OFF 
GO
ALTER DATABASE [GmwogShopDb] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [GmwogShopDb] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [GmwogShopDb] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [GmwogShopDb] SET OPTIMIZED_LOCKING = OFF 
GO
ALTER DATABASE [GmwogShopDb] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [GmwogShopDb] SET QUERY_STORE = ON
GO
ALTER DATABASE [GmwogShopDb] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [GmwogShopDb]
GO
/****** Object:  Table [dbo].[Accounts]    Script Date: 18.12.2026 23:32:35 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Accounts](
	[AccountId] [int] IDENTITY(1,1) NOT NULL,
	[Login] [nvarchar](50) NOT NULL,
	[PassHash] [nvarchar](256) NOT NULL,
	[RoleId] [int] NOT NULL,
	[RegDate] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[AccountId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BasketItems]    Script Date: 18.12.2026 23:32:35 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BasketItems](
	[BasketItemId] [int] IDENTITY(1,1) NOT NULL,
	[AccountId] [int] NOT NULL,
	[GoodId] [int] NOT NULL,
	[Qty] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[BasketItemId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CustomerOrders]    Script Date: 18.12.2026 23:32:35 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CustomerOrders](
	[OrderId] [int] IDENTITY(1,1) NOT NULL,
	[AccountId] [int] NOT NULL,
	[CreatedDate] [datetime2](7) NOT NULL,
	[ShippingTypeId] [int] NOT NULL,
	[PvzId] [int] NULL,
	[AddressText] [nvarchar](300) NULL,
	[StateId] [int] NOT NULL,
	[TotalSum] [decimal](12, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[OrderId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Goods]    Script Date: 18.12.2026 23:32:35 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Goods](
	[GoodId] [int] IDENTITY(1,1) NOT NULL,
	[CategoryId] [int] NOT NULL,
	[Title] [nvarchar](150) NOT NULL,
	[Price] [decimal](10, 2) NOT NULL,
	[Description] [nvarchar](1000) NULL,
	[PhotoFile] [nvarchar](200) NOT NULL,
	[StockQty] [int] NOT NULL,
	[PackQty] [int] NULL,
	[IsActive] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[GoodId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GoodsCategories]    Script Date: 18.12.2026 23:32:35 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GoodsCategories](
	[CategoryId] [int] IDENTITY(1,1) NOT NULL,
	[Title] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[CategoryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GoodsReviews]    Script Date: 18.12.2026 23:32:35 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GoodsReviews](
	[ReviewId] [int] IDENTITY(1,1) NOT NULL,
	[GoodId] [int] NOT NULL,
	[AccountId] [int] NOT NULL,
	[Score] [int] NOT NULL,
	[ReviewText] [nvarchar](1000) NULL,
	[CreatedDate] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ReviewId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[OrderPositions]    Script Date: 18.12.2026 23:32:35 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderPositions](
	[PositionId] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[GoodId] [int] NOT NULL,
	[Qty] [int] NOT NULL,
	[PriceAtOrder] [decimal](10, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[PositionId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[OrderStates]    Script Date: 18.12.2026 23:32:35 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderStates](
	[StateId] [int] NOT NULL,
	[Title] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[StateId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PvzPoints]    Script Date: 18.12.2026 23:32:35 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PvzPoints](
	[PvzId] [int] IDENTITY(1,1) NOT NULL,
	[City] [nvarchar](80) NOT NULL,
	[Address] [nvarchar](250) NOT NULL,
	[Schedule] [nvarchar](100) NOT NULL,
	[IsActive] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[PvzId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ShippingTypes]    Script Date: 18.12.2026 23:32:35 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ShippingTypes](
	[ShippingTypeId] [int] NOT NULL,
	[Title] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ShippingTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UserRoles]    Script Date: 18.12.2026 23:32:35 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UserRoles](
	[RoleId] [int] NOT NULL,
	[Title] [nvarchar](40) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[WishItems]    Script Date: 18.12.2026 23:32:35 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[WishItems](
	[WishItemId] [int] IDENTITY(1,1) NOT NULL,
	[AccountId] [int] NOT NULL,
	[GoodId] [int] NOT NULL,
	[AddedDate] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[WishItemId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Goods] ON 

INSERT [dbo].[Goods] ([GoodId], [CategoryId], [Title], [Price], [Description], [PhotoFile], [StockQty], [PackQty], [IsActive]) VALUES (1, 1, N'Термос металлический 500 мл', CAST(890.00 AS Decimal(10, 2)), N'Термос из нержавеющей стали с двойными стенками. Держит тепло до 12 часов.', N'thermos.jpg', 15, NULL, 1)
INSERT [dbo].[Goods] ([GoodId], [CategoryId], [Title], [Price], [Description], [PhotoFile], [StockQty], [PackQty], [IsActive]) VALUES (2, 1, N'Набор губок для посуды', CAST(149.00 AS Decimal(10, 2)), N'Двусторонние поролоновые губки для мытья посуды и кухонных поверхностей.', N'sponges.jpg', 40, 5, 1)
INSERT [dbo].[Goods] ([GoodId], [CategoryId], [Title], [Price], [Description], [PhotoFile], [StockQty], [PackQty], [IsActive]) VALUES (3, 1, N'Керамическая кружка 350 мл', CAST(320.00 AS Decimal(10, 2)), N'Белая керамическая кружка классической формы, подходит для посудомоечной машины.', N'mug.jpg', 22, NULL, 1)
INSERT [dbo].[Goods] ([GoodId], [CategoryId], [Title], [Price], [Description], [PhotoFile], [StockQty], [PackQty], [IsActive]) VALUES (4, 2, N'Кабель USB Type-C 1.5 м', CAST(290.00 AS Decimal(10, 2)), N'Прочный кабель для зарядки и передачи данных, поддержка тока до 3 А.', N'usb_cable.jpg', 35, NULL, 1)
INSERT [dbo].[Goods] ([GoodId], [CategoryId], [Title], [Price], [Description], [PhotoFile], [StockQty], [PackQty], [IsActive]) VALUES (5, 2, N'Компьютерная мышь беспроводная', CAST(750.00 AS Decimal(10, 2)), N'Оптическая мышь 2.4 ГГц с USB-приемником, работает от одной батарейки AA.', N'mouse.jpg', 12, NULL, 1)
INSERT [dbo].[Goods] ([GoodId], [CategoryId], [Title], [Price], [Description], [PhotoFile], [StockQty], [PackQty], [IsActive]) VALUES (6, 2, N'Флешка USB 64 ГБ', CAST(540.00 AS Decimal(10, 2)), N'Компактный USB-накопитель с интерфейсом USB 3.0 и пластиковым корпусом.', N'flash_drive.jpg', 18, NULL, 1)
INSERT [dbo].[Goods] ([GoodId], [CategoryId], [Title], [Price], [Description], [PhotoFile], [StockQty], [PackQty], [IsActive]) VALUES (7, 3, N'Блокнот А5 в клетку', CAST(210.00 AS Decimal(10, 2)), N'Тетрадь на спирали, 80 листов, плотная бумага 80 г/м2.', N'notebook.jpg', 28, NULL, 1)
INSERT [dbo].[Goods] ([GoodId], [CategoryId], [Title], [Price], [Description], [PhotoFile], [StockQty], [PackQty], [IsActive]) VALUES (8, 3, N'Набор шариковых ручек', CAST(180.00 AS Decimal(10, 2)), N'Синие шариковые ручки с толщиной линии 0.7 мм.', N'pens.jpg', 50, 10, 1)
INSERT [dbo].[Goods] ([GoodId], [CategoryId], [Title], [Price], [Description], [PhotoFile], [StockQty], [PackQty], [IsActive]) VALUES (9, 4, N'Фонарик светодиодный', CAST(430.00 AS Decimal(10, 2)), N'Карманный алюминиевый фонарь с тремя режимами яркости.', N'flashlight.jpg', 0, NULL, 1)
INSERT [dbo].[Goods] ([GoodId], [CategoryId], [Title], [Price], [Description], [PhotoFile], [StockQty], [PackQty], [IsActive]) VALUES (10, 4, N'Бутылка для воды спортивная', CAST(390.00 AS Decimal(10, 2)), N'Легкая бутылка объемом 700 мл с откидной крышкой.', N'bottle.jpg', 20, NULL, 1)
SET IDENTITY_INSERT [dbo].[Goods] OFF
GO
SET IDENTITY_INSERT [dbo].[GoodsCategories] ON 

INSERT [dbo].[GoodsCategories] ([CategoryId], [Title]) VALUES (4, N'Аксессуары')
INSERT [dbo].[GoodsCategories] ([CategoryId], [Title]) VALUES (1, N'Для дома')
INSERT [dbo].[GoodsCategories] ([CategoryId], [Title]) VALUES (3, N'Канцелярия')
INSERT [dbo].[GoodsCategories] ([CategoryId], [Title]) VALUES (2, N'Электроника')
SET IDENTITY_INSERT [dbo].[GoodsCategories] OFF
GO
INSERT [dbo].[OrderStates] ([StateId], [Title]) VALUES (2, N'В обработке')
INSERT [dbo].[OrderStates] ([StateId], [Title]) VALUES (4, N'Готов к выдаче')
INSERT [dbo].[OrderStates] ([StateId], [Title]) VALUES (6, N'Отменён')
INSERT [dbo].[OrderStates] ([StateId], [Title]) VALUES (1, N'Оформлен')
INSERT [dbo].[OrderStates] ([StateId], [Title]) VALUES (3, N'Передан в доставку')
INSERT [dbo].[OrderStates] ([StateId], [Title]) VALUES (5, N'Получен')
GO
SET IDENTITY_INSERT [dbo].[PvzPoints] ON 

INSERT [dbo].[PvzPoints] ([PvzId], [City], [Address], [Schedule], [IsActive]) VALUES (1, N'Москва', N'ул. Тверская, д. 12', N'09:00 - 21:00', 1)
INSERT [dbo].[PvzPoints] ([PvzId], [City], [Address], [Schedule], [IsActive]) VALUES (2, N'Москва', N'пр-т Мира, д. 48', N'10:00 - 22:00', 1)
INSERT [dbo].[PvzPoints] ([PvzId], [City], [Address], [Schedule], [IsActive]) VALUES (3, N'Москва', N'Ленинградский пр-т, д. 31', N'09:00 - 20:00', 1)
INSERT [dbo].[PvzPoints] ([PvzId], [City], [Address], [Schedule], [IsActive]) VALUES (4, N'Москва', N'ул. Профсоюзная, д. 65', N'09:00 - 21:00', 1)
SET IDENTITY_INSERT [dbo].[PvzPoints] OFF
GO
INSERT [dbo].[ShippingTypes] ([ShippingTypeId], [Title]) VALUES (2, N'Доставка')
INSERT [dbo].[ShippingTypes] ([ShippingTypeId], [Title]) VALUES (1, N'Самовывоз')
GO
INSERT [dbo].[UserRoles] ([RoleId], [Title]) VALUES (2, N'Admin')
INSERT [dbo].[UserRoles] ([RoleId], [Title]) VALUES (1, N'Customer')
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Accounts__5E55825BB2E663B5]    Script Date: 18.12.2026 23:32:41 ******/
ALTER TABLE [dbo].[Accounts] ADD UNIQUE NONCLUSTERED 
(
	[Login] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_Basket_AccountGood]    Script Date: 18.12.2026 23:32:41 ******/
ALTER TABLE [dbo].[BasketItems] ADD  CONSTRAINT [UQ_Basket_AccountGood] UNIQUE NONCLUSTERED 
(
	[AccountId] ASC,
	[GoodId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__GoodsCat__2CB664DCC3EFD1FF]    Script Date: 18.12.2026 23:32:41 ******/
ALTER TABLE [dbo].[GoodsCategories] ADD UNIQUE NONCLUSTERED 
(
	[Title] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__OrderSta__2CB664DCD519A21B]    Script Date: 18.12.2026 23:32:41 ******/
ALTER TABLE [dbo].[OrderStates] ADD UNIQUE NONCLUSTERED 
(
	[Title] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Shipping__2CB664DC9BBBEAFE]    Script Date: 18.12.2026 23:32:41 ******/
ALTER TABLE [dbo].[ShippingTypes] ADD UNIQUE NONCLUSTERED 
(
	[Title] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__UserRole__2CB664DC3D4DEFA5]    Script Date: 18.12.2026 23:32:41 ******/
ALTER TABLE [dbo].[UserRoles] ADD UNIQUE NONCLUSTERED 
(
	[Title] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_Wish_AccountGood]    Script Date: 18.12.2026 23:32:41 ******/
ALTER TABLE [dbo].[WishItems] ADD  CONSTRAINT [UQ_Wish_AccountGood] UNIQUE NONCLUSTERED 
(
	[AccountId] ASC,
	[GoodId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Accounts] ADD  DEFAULT ((1)) FOR [RoleId]
GO
ALTER TABLE [dbo].[Accounts] ADD  DEFAULT (sysdatetime()) FOR [RegDate]
GO
ALTER TABLE [dbo].[CustomerOrders] ADD  DEFAULT (sysdatetime()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[CustomerOrders] ADD  DEFAULT ((1)) FOR [StateId]
GO
ALTER TABLE [dbo].[Goods] ADD  DEFAULT ((0)) FOR [StockQty]
GO
ALTER TABLE [dbo].[Goods] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[GoodsReviews] ADD  DEFAULT (sysdatetime()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[PvzPoints] ADD  DEFAULT (N'09:00 - 21:00') FOR [Schedule]
GO
ALTER TABLE [dbo].[PvzPoints] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[WishItems] ADD  DEFAULT (sysdatetime()) FOR [AddedDate]
GO
ALTER TABLE [dbo].[Accounts]  WITH CHECK ADD  CONSTRAINT [FK_Accounts_Role] FOREIGN KEY([RoleId])
REFERENCES [dbo].[UserRoles] ([RoleId])
GO
ALTER TABLE [dbo].[Accounts] CHECK CONSTRAINT [FK_Accounts_Role]
GO
ALTER TABLE [dbo].[BasketItems]  WITH CHECK ADD  CONSTRAINT [FK_Basket_Account] FOREIGN KEY([AccountId])
REFERENCES [dbo].[Accounts] ([AccountId])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[BasketItems] CHECK CONSTRAINT [FK_Basket_Account]
GO
ALTER TABLE [dbo].[BasketItems]  WITH CHECK ADD  CONSTRAINT [FK_Basket_Good] FOREIGN KEY([GoodId])
REFERENCES [dbo].[Goods] ([GoodId])
GO
ALTER TABLE [dbo].[BasketItems] CHECK CONSTRAINT [FK_Basket_Good]
GO
ALTER TABLE [dbo].[CustomerOrders]  WITH CHECK ADD  CONSTRAINT [FK_Orders_Account] FOREIGN KEY([AccountId])
REFERENCES [dbo].[Accounts] ([AccountId])
GO
ALTER TABLE [dbo].[CustomerOrders] CHECK CONSTRAINT [FK_Orders_Account]
GO
ALTER TABLE [dbo].[CustomerOrders]  WITH CHECK ADD  CONSTRAINT [FK_Orders_Pvz] FOREIGN KEY([PvzId])
REFERENCES [dbo].[PvzPoints] ([PvzId])
GO
ALTER TABLE [dbo].[CustomerOrders] CHECK CONSTRAINT [FK_Orders_Pvz]
GO
ALTER TABLE [dbo].[CustomerOrders]  WITH CHECK ADD  CONSTRAINT [FK_Orders_ShippingType] FOREIGN KEY([ShippingTypeId])
REFERENCES [dbo].[ShippingTypes] ([ShippingTypeId])
GO
ALTER TABLE [dbo].[CustomerOrders] CHECK CONSTRAINT [FK_Orders_ShippingType]
GO
ALTER TABLE [dbo].[CustomerOrders]  WITH CHECK ADD  CONSTRAINT [FK_Orders_State] FOREIGN KEY([StateId])
REFERENCES [dbo].[OrderStates] ([StateId])
GO
ALTER TABLE [dbo].[CustomerOrders] CHECK CONSTRAINT [FK_Orders_State]
GO
ALTER TABLE [dbo].[Goods]  WITH CHECK ADD  CONSTRAINT [FK_Goods_Category] FOREIGN KEY([CategoryId])
REFERENCES [dbo].[GoodsCategories] ([CategoryId])
GO
ALTER TABLE [dbo].[Goods] CHECK CONSTRAINT [FK_Goods_Category]
GO
ALTER TABLE [dbo].[GoodsReviews]  WITH CHECK ADD  CONSTRAINT [FK_Reviews_Account] FOREIGN KEY([AccountId])
REFERENCES [dbo].[Accounts] ([AccountId])
GO
ALTER TABLE [dbo].[GoodsReviews] CHECK CONSTRAINT [FK_Reviews_Account]
GO
ALTER TABLE [dbo].[GoodsReviews]  WITH CHECK ADD  CONSTRAINT [FK_Reviews_Good] FOREIGN KEY([GoodId])
REFERENCES [dbo].[Goods] ([GoodId])
GO
ALTER TABLE [dbo].[GoodsReviews] CHECK CONSTRAINT [FK_Reviews_Good]
GO
ALTER TABLE [dbo].[OrderPositions]  WITH CHECK ADD  CONSTRAINT [FK_OrderPositions_Good] FOREIGN KEY([GoodId])
REFERENCES [dbo].[Goods] ([GoodId])
GO
ALTER TABLE [dbo].[OrderPositions] CHECK CONSTRAINT [FK_OrderPositions_Good]
GO
ALTER TABLE [dbo].[OrderPositions]  WITH CHECK ADD  CONSTRAINT [FK_OrderPositions_Order] FOREIGN KEY([OrderId])
REFERENCES [dbo].[CustomerOrders] ([OrderId])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[OrderPositions] CHECK CONSTRAINT [FK_OrderPositions_Order]
GO
ALTER TABLE [dbo].[WishItems]  WITH CHECK ADD  CONSTRAINT [FK_Wish_Account] FOREIGN KEY([AccountId])
REFERENCES [dbo].[Accounts] ([AccountId])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[WishItems] CHECK CONSTRAINT [FK_Wish_Account]
GO
ALTER TABLE [dbo].[WishItems]  WITH CHECK ADD  CONSTRAINT [FK_Wish_Good] FOREIGN KEY([GoodId])
REFERENCES [dbo].[Goods] ([GoodId])
GO
ALTER TABLE [dbo].[WishItems] CHECK CONSTRAINT [FK_Wish_Good]
GO
ALTER TABLE [dbo].[BasketItems]  WITH CHECK ADD CHECK  (([Qty]>(0)))
GO
ALTER TABLE [dbo].[CustomerOrders]  WITH CHECK ADD CHECK  (([TotalSum]>=(0)))
GO
ALTER TABLE [dbo].[CustomerOrders]  WITH CHECK ADD  CONSTRAINT [CK_Orders_Destination] CHECK  (([ShippingTypeId]=(1) AND [PvzId] IS NOT NULL AND [AddressText] IS NULL OR [ShippingTypeId]=(2) AND [AddressText] IS NOT NULL AND [PvzId] IS NULL))
GO
ALTER TABLE [dbo].[CustomerOrders] CHECK CONSTRAINT [CK_Orders_Destination]
GO
ALTER TABLE [dbo].[Goods]  WITH CHECK ADD CHECK  (([PackQty] IS NULL OR [PackQty]>(0)))
GO
ALTER TABLE [dbo].[Goods]  WITH CHECK ADD CHECK  (([Price]>=(0)))
GO
ALTER TABLE [dbo].[Goods]  WITH CHECK ADD CHECK  (([StockQty]>=(0)))
GO
ALTER TABLE [dbo].[GoodsReviews]  WITH CHECK ADD CHECK  (([Score]>=(1) AND [Score]<=(5)))
GO
ALTER TABLE [dbo].[OrderPositions]  WITH CHECK ADD CHECK  (([PriceAtOrder]>=(0)))
GO
ALTER TABLE [dbo].[OrderPositions]  WITH CHECK ADD CHECK  (([Qty]>(0)))
GO
USE [master]
GO
ALTER DATABASE [GmwogShopDb] SET  READ_WRITE 
GO

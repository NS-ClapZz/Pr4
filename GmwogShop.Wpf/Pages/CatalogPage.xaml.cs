using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GmwogShop.Shared.Models;

namespace GmwogShop.Wpf.Pages
{
    public partial class CatalogPage : Page
    {
        private readonly MainWindow _main;

        public CatalogPage(MainWindow main)
        {
            InitializeComponent();
            _main = main;
            Loaded += CatalogPage_Loaded;
        }

        private async void CatalogPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadCategoriesAsync();
            await LoadGoodsAsync();
        }

        private async System.Threading.Tasks.Task LoadCategoriesAsync()
        {
            try
            {
                var cats = await ApiClient.Instance.GetCategoriesAsync();
                var list = new List<CategoryDto> { new CategoryDto { CategoryId = 0, Title = "Все категории" } };
                list.AddRange(cats);
                CmbCategory.ItemsSource = list;
                CmbCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки категорий: " + ex.Message);
            }
        }

        private async System.Threading.Tasks.Task LoadGoodsAsync()
        {
            try
            {
                int? catId = null;
                var selCat = CmbCategory.SelectedItem as CategoryDto;
                if (selCat != null && selCat.CategoryId > 0)
                    catId = selCat.CategoryId;

                decimal? minP = ParsePrice(TxtMinPrice.Text);
                decimal? maxP = ParsePrice(TxtMaxPrice.Text);

                var goods = await ApiClient.Instance.GetGoodsAsync(TxtSearch.Text, catId, minP, maxP);
                RenderGoods(goods);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить товары: " + ex.Message);
            }
        }

        private decimal? ParsePrice(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;
            decimal val;
            if (decimal.TryParse(text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out val))
                return val;
            return null;
        }

        private void RenderGoods(List<GoodDto> goods)
        {
            GoodsPanel.Children.Clear();

            if (goods.Count == 0)
            {
                GoodsPanel.Children.Add(new TextBlock
                {
                    Text = "По заданным условиям товары не найдены.",
                    FontSize = 14,
                    Margin = new Thickness(10)
                });
                return;
            }

            foreach (var g in goods)
            {
                var card = new Border
                {
                    Width = 230,
                    Margin = new Thickness(6),
                    Padding = new Thickness(10),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(210, 210, 210)),
                    BorderThickness = new Thickness(1),
                    Background = Brushes.White
                };

                var stack = new StackPanel();

                var img = new Image
                {
                    Height = 135,
                    Stretch = Stretch.Uniform,
                    Margin = new Thickness(0, 0, 0, 8),
                    Source = ImageHelper.LoadProductImage(g.PhotoFile)
                };
                stack.Children.Add(img);

                stack.Children.Add(new TextBlock
                {
                    Text = g.Title,
                    FontSize = 14,
                    TextWrapping = TextWrapping.Wrap,
                    Height = 40,
                    Foreground = Brushes.Black
                });

                stack.Children.Add(new TextBlock
                {
                    Text = g.CategoryTitle,
                    FontSize = 12,
                    Foreground = Brushes.DimGray,
                    Margin = new Thickness(0, 2, 0, 4)
                });

                stack.Children.Add(new TextBlock
                {
                    Text = string.Format("{0:0.00} руб.", g.Price),
                    FontSize = 15,
                    Foreground = Brushes.Black,
                    Margin = new Thickness(0, 0, 0, 2)
                });

                string scoreText = g.ReviewCount > 0
                    ? string.Format("Оценка: {0:0.0} ({1})", g.AvgScore, g.ReviewCount)
                    : "Оценок пока нет";
                stack.Children.Add(new TextBlock
                {
                    Text = scoreText,
                    FontSize = 12,
                    Foreground = Brushes.DimGray
                });

                string stockText = (!g.IsActive || g.StockQty <= 0)
                    ? "Нет в наличии"
                    : "В наличии: " + g.StockQty + " шт.";
                stack.Children.Add(new TextBlock
                {
                    Text = stockText,
                    FontSize = 12,
                    Foreground = (!g.IsActive || g.StockQty <= 0) ? Brushes.DarkRed : Brushes.DarkGreen,
                    Margin = new Thickness(0, 2, 0, 6)
                });

                var btnOpen = new Button
                {
                    Content = "Подробнее",
                    Margin = new Thickness(0, 2, 0, 2)
                };
                int id = g.GoodId;
                btnOpen.Click += (s, ev) => _main.NavigateTo(new GoodPage(_main, id));
                stack.Children.Add(btnOpen);

                card.Child = stack;
                GoodsPanel.Children.Add(card);
            }
        }

        private async void BtnFilter_Click(object sender, RoutedEventArgs e)
        {
            await LoadGoodsAsync();
        }

        private async void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Text = "";
            TxtMinPrice.Text = "";
            TxtMaxPrice.Text = "";
            CmbCategory.SelectedIndex = 0;
            await LoadGoodsAsync();
        }
    }
}

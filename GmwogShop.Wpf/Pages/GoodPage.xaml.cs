using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GmwogShop.Shared.Models;

namespace GmwogShop.Wpf.Pages
{
    public partial class GoodPage : Page
    {
        private readonly MainWindow _main;
        private readonly int _goodId;
        private GoodDto _currentGood;

        public GoodPage(MainWindow main, int goodId)
        {
            InitializeComponent();
            _main = main;
            _goodId = goodId;
            Loaded += GoodPage_Loaded;
        }

        private async void GoodPage_Loaded(object sender, RoutedEventArgs e)
        {
            ReviewFormBorder.Visibility = ApiClient.Instance.IsAuthorized ? Visibility.Visible : Visibility.Collapsed;
            await LoadDetailsAsync();
        }

        private async System.Threading.Tasks.Task LoadDetailsAsync()
        {
            try
            {
                var details = await ApiClient.Instance.GetGoodDetailsAsync(_goodId);
                _currentGood = details.Good;

                ImgGood.Source = ImageHelper.LoadProductImage(_currentGood.PhotoFile);
                TxtTitle.Text = _currentGood.Title;
                TxtCategory.Text = "Категория: " + _currentGood.CategoryTitle;
                TxtPrice.Text = string.Format("Цена: {0:0.00} руб.", _currentGood.Price);
                TxtRating.Text = _currentGood.ReviewCount > 0
                    ? string.Format("Средняя оценка: {0:0.0} из 5 (отзывов: {1})", _currentGood.AvgScore, _currentGood.ReviewCount)
                    : "Средняя оценка: нет отзывов";
                TxtPack.Text = _currentGood.PackQty.HasValue
                    ? "Количество в упаковке: " + _currentGood.PackQty.Value + " шт."
                    : "";
                TxtPack.Visibility = _currentGood.PackQty.HasValue ? Visibility.Visible : Visibility.Collapsed;
                TxtDesc.Text = _currentGood.Description;

                bool canBuy = _currentGood.IsActive && _currentGood.StockQty > 0;
                if (canBuy)
                {
                    TxtStock.Text = "В наличии: " + _currentGood.StockQty + " шт.";
                    TxtStock.Foreground = Brushes.DarkGreen;
                }
                else
                {
                    TxtStock.Text = "Нет в наличии / недоступен для покупки";
                    TxtStock.Foreground = Brushes.DarkRed;
                }

                BtnAddCart.IsEnabled = canBuy;
                BtnBuyNow.IsEnabled = canBuy;

                ReviewsList.ItemsSource = details.Reviews;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товара: " + ex.Message);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            _main.NavigateTo(new CatalogPage(_main));
        }

        private int ReadQty()
        {
            int qty;
            if (!int.TryParse(TxtQty.Text, out qty) || qty <= 0)
                return 0;
            return qty;
        }

        private async void BtnAddCart_Click(object sender, RoutedEventArgs e)
        {
            if (!ApiClient.Instance.IsAuthorized)
            {
                MessageBox.Show("Сначала войдите в аккаунт.");
                return;
            }
            int qty = ReadQty();
            if (qty <= 0)
            {
                MessageBox.Show("Введите корректное количество.");
                return;
            }
            try
            {
                await ApiClient.Instance.AddToCartAsync(_goodId, qty);
                MessageBox.Show("Товар добавлен в корзину.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnBuyNow_Click(object sender, RoutedEventArgs e)
        {
            if (!ApiClient.Instance.IsAuthorized)
            {
                MessageBox.Show("Сначала войдите в аккаунт.");
                return;
            }
            int qty = ReadQty();
            if (qty <= 0)
            {
                MessageBox.Show("Введите корректное количество.");
                return;
            }
            if (_currentGood != null && qty > _currentGood.StockQty)
            {
                MessageBox.Show("На складе недостаточно товара.");
                return;
            }
            decimal total = _currentGood.Price * qty;
            _main.NavigateTo(new CheckoutPage(_main, _goodId, qty, _currentGood.Title, total));
        }

        private async void BtnWish_Click(object sender, RoutedEventArgs e)
        {
            if (!ApiClient.Instance.IsAuthorized)
            {
                MessageBox.Show("Сначала войдите в аккаунт.");
                return;
            }
            try
            {
                await ApiClient.Instance.AddWishAsync(_goodId);
                MessageBox.Show("Товар добавлен в избранное.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnSendReview_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var item = CmbScore.SelectedItem as ComboBoxItem;
                int score = int.Parse(item.Content.ToString());
                await ApiClient.Instance.AddReviewAsync(_goodId, score, TxtReview.Text);
                TxtReview.Text = "";
                await LoadDetailsAsync();
                MessageBox.Show("Отзыв добавлен.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

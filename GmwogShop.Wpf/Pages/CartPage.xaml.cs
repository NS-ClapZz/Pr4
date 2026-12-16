using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using GmwogShop.Shared.Models;

namespace GmwogShop.Wpf.Pages
{
    public partial class CartPage : Page
    {
        private readonly MainWindow _main;
        private List<CartItemDto> _items = new List<CartItemDto>();

        public CartPage(MainWindow main)
        {
            InitializeComponent();
            _main = main;
            Loaded += CartPage_Loaded;
        }

        private async void CartPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadCartAsync();
        }

        private async System.Threading.Tasks.Task LoadCartAsync()
        {
            try
            {
                _items = await ApiClient.Instance.GetCartAsync();
                GridCart.ItemsSource = _items;
                decimal sum = _items.Sum(i => i.LineSum);
                TxtTotal.Text = string.Format("Итого: {0:0.00} руб.", sum);
                BtnCheckout.IsEnabled = _items.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки корзины: " + ex.Message);
            }
        }

        private async void BtnMinus_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.Tag as CartItemDto;
            if (item == null) return;
            try
            {
                if (item.Qty <= 1)
                    await ApiClient.Instance.RemoveFromCartAsync(item.BasketItemId);
                else
                    await ApiClient.Instance.UpdateCartQtyAsync(item.BasketItemId, item.Qty - 1);
                await LoadCartAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnPlus_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.Tag as CartItemDto;
            if (item == null) return;
            try
            {
                await ApiClient.Instance.UpdateCartQtyAsync(item.BasketItemId, item.Qty + 1);
                await LoadCartAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.Tag as CartItemDto;
            if (item == null) return;
            try
            {
                await ApiClient.Instance.RemoveFromCartAsync(item.BasketItemId);
                await LoadCartAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnCheckout_Click(object sender, RoutedEventArgs e)
        {
            if (_items.Count == 0) return;
            decimal total = _items.Sum(i => i.LineSum);
            _main.NavigateTo(new CheckoutPage(_main, null, 0, "Товары из корзины (" + _items.Count + " поз.)", total));
        }
    }
}

using System;
using System.Windows;
using System.Windows.Controls;
using GmwogShop.Shared.Models;

namespace GmwogShop.Wpf.Pages
{
    public partial class WishPage : Page
    {
        private readonly MainWindow _main;

        public WishPage(MainWindow main)
        {
            InitializeComponent();
            _main = main;
            Loaded += WishPage_Loaded;
        }

        private async void WishPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadWishAsync();
        }

        private async System.Threading.Tasks.Task LoadWishAsync()
        {
            try
            {
                GridWish.ItemsSource = await ApiClient.Instance.GetWishListAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки избранного: " + ex.Message);
            }
        }

        private async void BtnToCart_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.Tag as WishItemDto;
            if (item == null) return;
            try
            {
                await ApiClient.Instance.AddToCartAsync(item.GoodId, 1);
                MessageBox.Show("Товар перенесен в корзину.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.Tag as WishItemDto;
            if (item == null) return;
            try
            {
                await ApiClient.Instance.RemoveWishAsync(item.GoodId);
                await LoadWishAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

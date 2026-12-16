using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using GmwogShop.Shared.Models;

namespace GmwogShop.Wpf.Pages
{
    public partial class AdminPage : Page
    {
        private readonly MainWindow _main;
        private int? _selectedGoodId;
        private int? _selectedCatId;
        private int? _selectedPvzId;

        public AdminPage(MainWindow main)
        {
            InitializeComponent();
            _main = main;
            Loaded += AdminPage_Loaded;
        }

        private async void AdminPage_Loaded(object sender, RoutedEventArgs e)
        {
            await RefreshAllAsync();
        }

        private async System.Threading.Tasks.Task RefreshAllAsync()
        {
            try
            {
                var cats = await ApiClient.Instance.GetCategoriesAsync();
                GridCats.ItemsSource = cats;
                CmbGoodCat.ItemsSource = cats;
                if (cats.Count > 0 && CmbGoodCat.SelectedIndex < 0)
                    CmbGoodCat.SelectedIndex = 0;

                GridGoods.ItemsSource = await ApiClient.Instance.GetGoodsAsync(null, null, null, null, true);
                GridPvz.ItemsSource = await ApiClient.Instance.GetPvzAsync(true);
                GridAllOrders.ItemsSource = await ApiClient.Instance.GetAllOrdersAsync();
                CmbOrderState.ItemsSource = await ApiClient.Instance.GetOrderStatesAsync();
                if (CmbOrderState.Items.Count > 0 && CmbOrderState.SelectedIndex < 0)
                    CmbOrderState.SelectedIndex = 0;
                GridReviews.ItemsSource = await ApiClient.Instance.GetAllReviewsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void GridGoods_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var g = GridGoods.SelectedItem as GoodDto;
            if (g == null) return;
            _selectedGoodId = g.GoodId;
            TxtGoodTitle.Text = g.Title;
            TxtGoodPrice.Text = g.Price.ToString(CultureInfo.InvariantCulture);
            TxtGoodStock.Text = g.StockQty.ToString();
            TxtGoodPack.Text = g.PackQty.HasValue ? g.PackQty.Value.ToString() : "";
            TxtGoodPhoto.Text = g.PhotoFile;
            TxtGoodDesc.Text = g.Description;
            ChkGoodActive.IsChecked = g.IsActive;

            foreach (CategoryDto c in CmbGoodCat.Items)
            {
                if (c.CategoryId == g.CategoryId)
                {
                    CmbGoodCat.SelectedItem = c;
                    break;
                }
            }
        }

        private SaveGoodRequest BuildGoodRequest()
        {
            var cat = CmbGoodCat.SelectedItem as CategoryDto;
            if (cat == null) throw new Exception("Выберите категорию.");

            decimal price;
            if (!decimal.TryParse(TxtGoodPrice.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out price))
                throw new Exception("Некорректная цена.");

            int stock;
            if (!int.TryParse(TxtGoodStock.Text, out stock))
                throw new Exception("Некорректный остаток.");

            int? pack = null;
            if (!string.IsNullOrWhiteSpace(TxtGoodPack.Text))
            {
                int p;
                if (!int.TryParse(TxtGoodPack.Text, out p) || p <= 0)
                    throw new Exception("Некорректное количество в упаковке.");
                pack = p;
            }

            return new SaveGoodRequest
            {
                CategoryId = cat.CategoryId,
                Title = TxtGoodTitle.Text,
                Price = price,
                StockQty = stock,
                PackQty = pack,
                PhotoFile = TxtGoodPhoto.Text,
                Description = TxtGoodDesc.Text,
                IsActive = ChkGoodActive.IsChecked == true
            };
        }

        private async void BtnAddGood_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await ApiClient.Instance.CreateGoodAsync(BuildGoodRequest());
                await RefreshAllAsync();
                MessageBox.Show("Товар добавлен.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnSaveGood_Click(object sender, RoutedEventArgs e)
        {
            if (!_selectedGoodId.HasValue)
            {
                MessageBox.Show("Выберите товар из списка.");
                return;
            }
            try
            {
                await ApiClient.Instance.UpdateGoodAsync(_selectedGoodId.Value, BuildGoodRequest());
                await RefreshAllAsync();
                MessageBox.Show("Изменения сохранены.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnClearGood_Click(object sender, RoutedEventArgs e)
        {
            _selectedGoodId = null;
            TxtGoodTitle.Text = "";
            TxtGoodPrice.Text = "";
            TxtGoodStock.Text = "0";
            TxtGoodPack.Text = "";
            TxtGoodPhoto.Text = "mug.jpg";
            TxtGoodDesc.Text = "";
            ChkGoodActive.IsChecked = true;
        }

        private void GridCats_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var c = GridCats.SelectedItem as CategoryDto;
            if (c == null) return;
            _selectedCatId = c.CategoryId;
            TxtCatTitle.Text = c.Title;
        }

        private async void BtnAddCat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await ApiClient.Instance.CreateCategoryAsync(TxtCatTitle.Text);
                await RefreshAllAsync();
                MessageBox.Show("Категория добавлена.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnSaveCat_Click(object sender, RoutedEventArgs e)
        {
            if (!_selectedCatId.HasValue) return;
            try
            {
                await ApiClient.Instance.UpdateCategoryAsync(_selectedCatId.Value, TxtCatTitle.Text);
                await RefreshAllAsync();
                MessageBox.Show("Категория обновлена.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void GridPvz_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var p = GridPvz.SelectedItem as PvzDto;
            if (p == null) return;
            _selectedPvzId = p.PvzId;
            TxtPvzCity.Text = p.City;
            TxtPvzAddr.Text = p.Address;
            TxtPvzSchedule.Text = p.Schedule;
            ChkPvzActive.IsChecked = p.IsActive;
        }

        private async void BtnAddPvz_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await ApiClient.Instance.CreatePvzAsync(new SavePvzRequest
                {
                    City = TxtPvzCity.Text,
                    Address = TxtPvzAddr.Text,
                    Schedule = TxtPvzSchedule.Text,
                    IsActive = ChkPvzActive.IsChecked == true
                });
                await RefreshAllAsync();
                MessageBox.Show("ПВЗ добавлен.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnSavePvz_Click(object sender, RoutedEventArgs e)
        {
            if (!_selectedPvzId.HasValue) return;
            try
            {
                await ApiClient.Instance.UpdatePvzAsync(_selectedPvzId.Value, new SavePvzRequest
                {
                    City = TxtPvzCity.Text,
                    Address = TxtPvzAddr.Text,
                    Schedule = TxtPvzSchedule.Text,
                    IsActive = ChkPvzActive.IsChecked == true
                });
                await RefreshAllAsync();
                MessageBox.Show("ПВЗ обновлен.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnSetOrderState_Click(object sender, RoutedEventArgs e)
        {
            var order = GridAllOrders.SelectedItem as OrderDto;
            var state = CmbOrderState.SelectedItem as OrderStateDto;
            if (order == null || state == null)
            {
                MessageBox.Show("Выберите заказ и статус.");
                return;
            }
            try
            {
                await ApiClient.Instance.UpdateOrderStateAsync(order.OrderId, state.StateId);
                await RefreshAllAsync();
                MessageBox.Show("Статус заказа обновлен.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnDelReview_Click(object sender, RoutedEventArgs e)
        {
            var review = GridReviews.SelectedItem as ReviewDto;
            if (review == null)
            {
                MessageBox.Show("Выберите отзыв.");
                return;
            }
            try
            {
                await ApiClient.Instance.DeleteReviewAsync(review.ReviewId);
                await RefreshAllAsync();
                MessageBox.Show("Отзыв удален.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

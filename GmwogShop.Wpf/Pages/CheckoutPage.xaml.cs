using System;
using System.Windows;
using System.Windows.Controls;
using GmwogShop.Shared.Models;

namespace GmwogShop.Wpf.Pages
{
    public partial class CheckoutPage : Page
    {
        private readonly MainWindow _main;
        private readonly int? _singleGoodId;
        private readonly int _singleQty;
        private readonly decimal _totalSum;

        public CheckoutPage(MainWindow main, int? singleGoodId, int singleQty, string summary, decimal totalSum)
        {
            InitializeComponent();
            _main = main;
            _singleGoodId = singleGoodId;
            _singleQty = singleQty;
            _totalSum = totalSum;

            TxtSummary.Text = "Состав: " + summary;
            TxtTotal.Text = string.Format("Сумма заказа: {0:0.00} руб.", totalSum);

            if (_totalSum < 600m)
            {
                RbDelivery.IsEnabled = false;
                TxtDeliveryHint.Text = "Сумма меньше 600 руб. - доступен только самовывоз из ПВЗ.";
                TxtDeliveryHint.Visibility = Visibility.Visible;
            }

            Loaded += CheckoutPage_Loaded;
        }

        private async void CheckoutPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var pvzList = await ApiClient.Instance.GetPvzAsync();
                CmbPvz.ItemsSource = pvzList;
                if (pvzList.Count > 0)
                    CmbPvz.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки ПВЗ: " + ex.Message);
            }
        }

        private void ShippingMode_Changed(object sender, RoutedEventArgs e)
        {
            if (PanelPvz == null || PanelAddress == null) return;
            bool pickup = RbPickup.IsChecked == true;
            PanelPvz.Visibility = pickup ? Visibility.Visible : Visibility.Collapsed;
            PanelAddress.Visibility = pickup ? Visibility.Collapsed : Visibility.Visible;
        }

        private async void BtnConfirm_Click(object sender, RoutedEventArgs e)
        {
            bool pickup = RbPickup.IsChecked == true;
            var req = new CreateOrderRequest
            {
                ShippingTypeId = pickup ? 1 : 2,
                SingleGoodId = _singleGoodId,
                SingleQty = _singleQty
            };

            if (pickup)
            {
                var pvz = CmbPvz.SelectedItem as PvzDto;
                if (pvz == null)
                {
                    MessageBox.Show("Выберите ПВЗ.");
                    return;
                }
                req.PvzId = pvz.PvzId;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(TxtAddress.Text))
                {
                    MessageBox.Show("Укажите адрес доставки.");
                    return;
                }
                req.AddressText = TxtAddress.Text.Trim();
            }

            try
            {
                var created = await ApiClient.Instance.CreateOrderAsync(req);
                MessageBox.Show("Заказ #" + created.OrderId + " оформлен.");
                _main.NavigateTo(new OrdersPage(_main));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка оформления");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (_singleGoodId.HasValue)
                _main.NavigateTo(new GoodPage(_main, _singleGoodId.Value));
            else
                _main.NavigateTo(new CartPage(_main));
        }
    }
}

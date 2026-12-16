using System;
using System.Windows;
using System.Windows.Controls;
using GmwogShop.Shared.Models;

namespace GmwogShop.Wpf.Pages
{
    public partial class OrdersPage : Page
    {
        private readonly MainWindow _main;
        private bool _ready = false;

        public OrdersPage(MainWindow main)
        {
            InitializeComponent();
            _main = main;
            Loaded += OrdersPage_Loaded;
        }

        private async void OrdersPage_Loaded(object sender, RoutedEventArgs e)
        {
            _ready = true;
            await LoadOrdersAsync();
        }

        private async System.Threading.Tasks.Task LoadOrdersAsync()
        {
            if (!_ready) return;
            try
            {
                var sel = CmbSort.SelectedItem as ComboBoxItem;
                string sort = (sel != null && sel.Tag != null) ? sel.Tag.ToString() : "desc";
                var orders = await ApiClient.Instance.GetMyOrdersAsync(sort);
                GridOrders.ItemsSource = orders;
                GridPositions.ItemsSource = null;
                TxtOrderTotal.Text = "Итого: -";
                if (orders.Count > 0)
                    GridOrders.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов: " + ex.Message);
            }
        }

        private async void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            await LoadOrdersAsync();
        }

        private void GridOrders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var order = GridOrders.SelectedItem as OrderDto;
            if (order == null) return;
            GridPositions.ItemsSource = order.Positions;
            TxtOrderTotal.Text = string.Format("Итого по заказу №{0}: {1:0.00} руб.", order.OrderId, order.TotalSum);
        }
    }
}

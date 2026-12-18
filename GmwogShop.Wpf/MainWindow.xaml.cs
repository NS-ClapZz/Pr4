using System.Windows;
using System.Windows.Controls;
using GmwogShop.Wpf.Pages;

namespace GmwogShop.Wpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            UpdateHeader();
            NavigateTo(new CatalogPage(this));
        }

        public void NavigateTo(Page page)
        {
            MainFrame.Navigate(page);
        }

        public void UpdateHeader()
        {
            bool auth = ApiClient.Instance.IsAuthorized;
            bool admin = ApiClient.Instance.IsAdmin;

            BtnWish.Visibility = auth ? Visibility.Visible : Visibility.Collapsed;
            BtnCart.Visibility = auth ? Visibility.Visible : Visibility.Collapsed;
            BtnOrders.Visibility = auth ? Visibility.Visible : Visibility.Collapsed;
            BtnAdmin.Visibility = admin ? Visibility.Visible : Visibility.Collapsed;

            BtnLogin.Visibility = auth ? Visibility.Collapsed : Visibility.Visible;
            BtnRegister.Visibility = auth ? Visibility.Collapsed : Visibility.Visible;
            BtnLogout.Visibility = auth ? Visibility.Visible : Visibility.Collapsed;

            if (auth)
            {
                string roleRu = admin ? "Администратор" : "Покупатель";
                TxtUser.Text = ApiClient.Instance.LoginName + " (" + roleRu + ")";
            }
            else
            {
                TxtUser.Text = "Гость";
            }
        }

        private void BtnCatalog_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo(new CatalogPage(this));
        }

        private void BtnWish_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo(new WishPage(this));
        }

        private void BtnCart_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo(new CartPage(this));
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo(new OrdersPage(this));
        }

        private void BtnAdmin_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo(new AdminPage(this));
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo(new LoginPage(this));
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo(new RegisterPage(this));
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            ApiClient.Instance.Logout();
            UpdateHeader();
            NavigateTo(new CatalogPage(this));
        }
    }
}

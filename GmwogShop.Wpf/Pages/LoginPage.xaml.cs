using System;
using System.Windows;
using System.Windows.Controls;

namespace GmwogShop.Wpf.Pages
{
    public partial class LoginPage : Page
    {
        private readonly MainWindow _main;

        public LoginPage(MainWindow main)
        {
            InitializeComponent();
            _main = main;
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await ApiClient.Instance.LoginAsync(TxtLogin.Text, PwdPass.Password);
                _main.UpdateHeader();
                _main.NavigateTo(new CatalogPage(_main));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка входа");
            }
        }

        private void BtnToReg_Click(object sender, RoutedEventArgs e)
        {
            _main.NavigateTo(new RegisterPage(_main));
        }
    }
}

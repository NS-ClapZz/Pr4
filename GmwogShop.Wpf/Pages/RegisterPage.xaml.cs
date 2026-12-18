using System;
using System.Windows;
using System.Windows.Controls;

namespace GmwogShop.Wpf.Pages
{
    public partial class RegisterPage : Page
    {
        private readonly MainWindow _main;

        public RegisterPage(MainWindow main)
        {
            InitializeComponent();
            _main = main;
        }

        private async void BtnReg_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await ApiClient.Instance.RegisterAsync(TxtLogin.Text, PwdPass.Password, PwdConfirm.Password);
                _main.UpdateHeader();
                _main.NavigateTo(new CatalogPage(_main));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка регистрации");
            }
        }

        private void BtnToLogin_Click(object sender, RoutedEventArgs e)
        {
            _main.NavigateTo(new LoginPage(_main));
        }
    }
}

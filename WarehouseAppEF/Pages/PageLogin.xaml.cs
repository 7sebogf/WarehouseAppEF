using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WarehouseAppEF.ApplicationData;

namespace WarehouseAppEF.Pages
{
    public partial class PageLogin : Page
    {
        public PageLogin()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var user = AppConnect.modelOdb.Users
                    .FirstOrDefault(x => x.Login == txtLogin.Text && x.Password == txtPassword.Password);

                if (user == null)
                {
                    txtError.Text = "Неверный логин или пароль!";
                    txtError.Visibility = Visibility.Visible;
                    return;
                }

                var mainWindow = (MainWindow)Application.Current.MainWindow;
                mainWindow.MainFrame.Navigate(new PageTasks(
                    user.Id,           // userId
                    user.Role,         // userRole
                    user.FullName,     // userName
                    user.Points ?? 0   // userPoints
                ));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainFrame.Navigate(new PageRegister());
        }
    }
}
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WarehouseAppEF.ApplicationData;

namespace WarehouseAppEF.Pages
{
    public partial class PageRegister : Page
    {
        public PageRegister()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (AppConnect.modelOdb.Users.Any(x => x.Login == txtLogin.Text))
                {
                    txtError.Text = "Пользователь с таким логином уже существует!";
                    txtError.Visibility = Visibility.Visible;
                    return;
                }

                if (txtPassword.Password != txtConfirmPassword.Password)
                {
                    txtError.Text = "Пароли не совпадают!";
                    txtError.Visibility = Visibility.Visible;
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtLogin.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Password) ||
                    string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    txtError.Text = "Заполните все обязательные поля!";
                    txtError.Visibility = Visibility.Visible;
                    return;
                }

                var newUser = new Users
                {
                    Login = txtLogin.Text,
                    Password = txtPassword.Password,
                    FullName = txtFullName.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text,
                    Role = "User",
                    Points = 0,
                    IsSubscribedToAI = false,
                    RegistrationDate = DateTime.Now
                };

                AppConnect.modelOdb.Users.Add(newUser);
                AppConnect.modelOdb.SaveChanges();

                MessageBox.Show("Регистрация успешна!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                var mainWindow = (MainWindow)Application.Current.MainWindow;
                mainWindow.MainFrame.Navigate(new PageLogin());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainFrame.Navigate(new PageLogin());
        }
    }
}
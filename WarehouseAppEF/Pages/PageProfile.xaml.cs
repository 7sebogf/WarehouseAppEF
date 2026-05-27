using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WarehouseAppEF.ApplicationData;

namespace WarehouseAppEF.Pages
{
    public partial class PageProfile : Page
    {
        private int _userId;
        private int _userPoints;

        public PageProfile(int userId, string userRole, int userPoints, bool isSubscribed,
                           string fullName, string login, string email, string phone)
        {
            InitializeComponent();
            _userId = userId;
            _userPoints = userPoints;

            txtFullName.Text = fullName;
            txtLogin.Text = login;
            txtRole.Text = userRole == "Admin" ? "Администратор" : (userRole == "Manager" ? "Менеджер" : "Пользователь");
            txtEmail.Text = string.IsNullOrEmpty(email) ? "не указан" : email;
            txtPhone.Text = string.IsNullOrEmpty(phone) ? "не указан" : phone;
            txtPoints.Text = userPoints.ToString();

            LoadAwards();
            LoadAISubscription(isSubscribed);
            LoadOrders();
        }

        private void LoadOrders()
        {
            var orders = AppConnect.modelOdb.Orders
                .Where(o => o.UserId == _userId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
            dgOrders.ItemsSource = orders;
        }

        private void LoadAwards()
        {
            string awards = "";
            if (_userPoints >= 10) awards += "🎖️ Новичок (10 баллов)\n";
            if (_userPoints >= 50) awards += "🏅 Активный пользователь (50 баллов)\n";
            if (_userPoints >= 100) awards += "⭐ Мастер склада (100 баллов)\n";
            if (_userPoints >= 150) awards += "👑 Эксперт (150 баллов)\n";
            if (string.IsNullOrEmpty(awards)) awards = "Пока нет наград";
            txtAwards.Text = awards;
        }

        private void LoadAISubscription(bool isSubscribed)
        {
            if (isSubscribed)
            {
                txtAISubscription.Text = "✅ Подписка активна! AI помощник доступен.";
                btnSubscribe.Visibility = Visibility.Collapsed;
            }
            else
            {
                txtAISubscription.Text = $"❌ Подписка не активна. Подключите AI помощника за 100 баллов.\n⭐ Ваш баланс: {_userPoints} баллов";
                btnSubscribe.Visibility = Visibility.Visible;
            }
        }

        private void SubscribeButton_Click(object sender, RoutedEventArgs e)
        {
            if (_userPoints >= 100)
            {
                var result = MessageBox.Show("Подключить подписку на AI помощника?\nСтоимость: 100 баллов",
                    "Подписка", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    var user = AppConnect.modelOdb.Users.FirstOrDefault(u => u.Id == _userId);
                    if (user != null)
                    {
                        user.Points = (user.Points ?? 0) - 100;
                        user.IsSubscribedToAI = true;
                        AppConnect.modelOdb.SaveChanges();

                        MessageBox.Show("Подписка активирована!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        var mainWindow = (MainWindow)Application.Current.MainWindow;
                        mainWindow.MainFrame.Navigate(new PageTasks(user.Id, user.Role, user.FullName, user.Points ?? 0));
                    }
                }
            }
            else
            {
                MessageBox.Show($"Недостаточно баллов! Нужно 100, у вас {_userPoints}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void InfoTab_Click(object sender, RoutedEventArgs e)
        {
            infoPanel.Visibility = Visibility.Visible;
            ordersPanel.Visibility = Visibility.Collapsed;
            awardsPanel.Visibility = Visibility.Collapsed;

            btnInfoTab.Background = System.Windows.Media.Brushes.LightBlue;
            btnOrdersTab.Background = System.Windows.Media.Brushes.LightGray;
            btnAwardsTab.Background = System.Windows.Media.Brushes.LightGray;
        }

        private void OrdersTab_Click(object sender, RoutedEventArgs e)
        {
            infoPanel.Visibility = Visibility.Collapsed;
            ordersPanel.Visibility = Visibility.Visible;
            awardsPanel.Visibility = Visibility.Collapsed;

            btnOrdersTab.Background = System.Windows.Media.Brushes.LightBlue;
            btnInfoTab.Background = System.Windows.Media.Brushes.LightGray;
            btnAwardsTab.Background = System.Windows.Media.Brushes.LightGray;

            LoadOrders();
        }

        private void AwardsTab_Click(object sender, RoutedEventArgs e)
        {
            infoPanel.Visibility = Visibility.Collapsed;
            ordersPanel.Visibility = Visibility.Collapsed;
            awardsPanel.Visibility = Visibility.Visible;

            btnAwardsTab.Background = System.Windows.Media.Brushes.LightBlue;
            btnInfoTab.Background = System.Windows.Media.Brushes.LightGray;
            btnOrdersTab.Background = System.Windows.Media.Brushes.LightGray;
        }

        private void dgOrders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgOrders.SelectedItem is Orders order)
            {
                var items = AppConnect.modelOdb.OrderItems.Where(oi => oi.OrderId == order.Id).ToList();
                string details = "";
                foreach (var item in items)
                {
                    details += $"📦 {item.ProductName} - {item.Quantity} шт x {item.Price:C} = {item.Total:C}\n";
                }
                txtOrderDetails.Text = string.IsNullOrEmpty(details) ? "Нет данных" : details;
            }
        }

        private void ExportOrders_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var orders = AppConnect.modelOdb.Orders.Where(o => o.UserId == _userId).ToList();

                string filePath = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    $"Заказы_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

                using (var writer = new System.IO.StreamWriter(filePath, false, System.Text.Encoding.UTF8))
                {
                    writer.WriteLine("Номер заказа;Дата;Сумма;Статус");
                    foreach (var order in orders)
                    {
                        writer.WriteLine($"{order.OrderNumber};{order.OrderDate:dd.MM.yyyy HH:mm};{order.TotalAmount:C};{order.Status}");
                    }
                }

                MessageBox.Show($"Экспорт выполнен!\nФайл сохранён на рабочем столе:\n{filePath}",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            var user = AppConnect.modelOdb.Users.FirstOrDefault(u => u.Id == _userId);
            if (user != null)
            {
                mainWindow.MainFrame.Navigate(new PageTasks(user.Id, user.Role, user.FullName, user.Points ?? 0));
            }
        }
    }
}
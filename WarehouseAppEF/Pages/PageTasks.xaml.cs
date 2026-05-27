using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WarehouseAppEF.ApplicationData;

namespace WarehouseAppEF.Pages
{
    public partial class PageTasks : Page
    {
        private int _userId;
        private string _userRole;
        private string _userName;
        private int _userPoints;

        public PageTasks(int userId, string userRole, string userName, int userPoints)
        {
            InitializeComponent();
            _userId = userId;
            _userRole = userRole;
            _userName = userName;
            _userPoints = userPoints;

            LoadCategories();
            LoadStatuses();
            LoadProducts();
            LoadStatistics();
            SetPermissionsByRole();

            txtUserInfo.Text = $"{userName} | {userRole} | {userPoints} баллов";
        }

        private void SetPermissionsByRole()
        {
            bool isAdmin = _userRole == "Admin";
            bool isManager = _userRole == "Manager";

            AddButton.Visibility = (isAdmin || isManager) ? Visibility.Visible : Visibility.Collapsed;
            EditButton.Visibility = (isAdmin || isManager) ? Visibility.Visible : Visibility.Collapsed;
            DeleteButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadCategories()
        {
            var categories = AppConnect.modelOdb.Categories.Select(c => c.Name).ToList();
            categories.Insert(0, "Все категории");
            CategoryFilter.ItemsSource = categories;
            CategoryFilter.SelectedIndex = 0;
        }

        private void LoadStatuses()
        {
            var statuses = AppConnect.modelOdb.Statuses.Select(s => s.Name).ToList();
            statuses.Insert(0, "Все статусы");
            StatusFilter.ItemsSource = statuses;
            StatusFilter.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            var products = AppConnect.modelOdb.Products.ToList();
            ProductsDataGrid.ItemsSource = products;
        }

        private void LoadStatistics()
        {
            var products = AppConnect.modelOdb.Products.ToList();
            txtTotalProducts.Text = products.Sum(p => p.Quantity ?? 0).ToString();
            txtLowStock.Text = products.Count(p => (p.Quantity ?? 0) > 0 && (p.Quantity ?? 0) <= 5).ToString();
            txtOutOfStock.Text = products.Count(p => (p.Quantity ?? 0) == 0).ToString();
            txtTotalValue.Text = string.Format("{0:C}", products.Sum(p => (p.Quantity ?? 0) * (p.Price ?? 0)));
        }

        private void ApplyFilters()
        {
            string search = SearchTextBox.Text.ToLower();
            string category = CategoryFilter.SelectedItem?.ToString();
            string status = StatusFilter.SelectedItem?.ToString();

            var products = AppConnect.modelOdb.Products.ToList();

            if (!string.IsNullOrEmpty(search))
                products = products.Where(p => p.Name.ToLower().Contains(search)).ToList();

            if (category != null && category != "Все категории")
            {
                var catId = AppConnect.modelOdb.Categories.FirstOrDefault(c => c.Name == category)?.Id;
                if (catId.HasValue)
                    products = products.Where(p => p.CategoryId == catId.Value).ToList();
            }

            if (status != null && status != "Все статусы")
            {
                var statId = AppConnect.modelOdb.Statuses.FirstOrDefault(s => s.Name == status)?.Id;
                if (statId.HasValue)
                    products = products.Where(p => p.StatusId == statId.Value).ToList();
            }

            ProductsDataGrid.ItemsSource = products;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void CategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            CategoryFilter.SelectedIndex = 0;
            StatusFilter.SelectedIndex = 0;
            LoadProducts();
            LoadStatistics();
            ApplyFilters();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddProductWindow();
            if (addWindow.ShowDialog() == true)
            {
                LoadProducts();
                LoadStatistics();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is Products product)
            {
                var editWindow = new AddProductWindow(product.Id);
                if (editWindow.ShowDialog() == true)
                {
                    LoadProducts();
                    LoadStatistics();
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования!");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is Products product)
            {
                if (MessageBox.Show($"Удалить товар \"{product.Name}\"?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    AppConnect.modelOdb.Products.Remove(product);
                    AppConnect.modelOdb.SaveChanges();
                    LoadProducts();
                    LoadStatistics();
                    MessageBox.Show("Товар удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления!");
            }
        }

        private void AIButton_Click(object sender, RoutedEventArgs e)
        {
            var user = AppConnect.modelOdb.Users.FirstOrDefault(u => u.Id == _userId);
            if (user == null)
            {
                MessageBox.Show("Пользователь не найден!");
                return;
            }

            if (user.IsSubscribedToAI == true)
            {
                var mainWindow = (MainWindow)Application.Current.MainWindow;
                mainWindow.MainFrame.Navigate(new PageAI());
            }
            else
            {
                MessageBox.Show("Доступ к AI помощнику открыт после подписки в профиле (100 баллов)",
                    "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ReportButton_Click(object sender, RoutedEventArgs e)
        {
            var products = AppConnect.modelOdb.Products.ToList();
            string report = "ОТЧЁТ ПО ТОВАРАМ\n\n";
            report += $"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}\n";
            report += $"Всего товаров: {products.Sum(p => p.Quantity ?? 0)} шт\n";
            report += $"Общая стоимость: {products.Sum(p => (p.Quantity ?? 0) * (p.Price ?? 0)):C}\n\n";
            report += "Товары с низким остатком:\n";
            foreach (var p in products.Where(p => (p.Quantity ?? 0) <= 5 && (p.Quantity ?? 0) > 0))
                report += $"- {p.Name} : {p.Quantity} шт\n";
            MessageBox.Show(report, "Отчёт", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainFrame.Navigate(new PageOrder(_userId));
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            var user = AppConnect.modelOdb.Users.FirstOrDefault(u => u.Id == _userId);
            if (user != null)
            {
                var mainWindow = (MainWindow)Application.Current.MainWindow;
                mainWindow.MainFrame.Navigate(new PageProfile(
                    user.Id, user.Role, user.Points ?? 0,
                    user.IsSubscribedToAI ?? false, user.FullName, user.Login, user.Email, user.Phone));
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainFrame.Navigate(new PageLogin());
        }
    }
}
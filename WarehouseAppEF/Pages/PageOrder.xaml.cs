using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WarehouseAppEF.ApplicationData;

namespace WarehouseAppEF.Pages
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total => Price * Quantity;
    }

    public partial class PageOrder : Page
    {
        private int _userId;
        private ObservableCollection<CartItem> _cart;

        public PageOrder(int userId)
        {
            InitializeComponent();
            _userId = userId;
            _cart = new ObservableCollection<CartItem>();
            dgCart.ItemsSource = _cart;
            LoadProducts();
            UpdateTotal();
        }

        private void LoadProducts()
        {
            var products = AppConnect.modelOdb.Products.Where(p => (p.Quantity ?? 0) > 0).ToList();
            cmbProducts.ItemsSource = products;
            if (products.Any()) cmbProducts.SelectedIndex = 0;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var product = cmbProducts.SelectedItem as Products;
            if (product == null) return;

            int quantity = int.TryParse(txtQuantity.Text, out int q) ? q : 1;
            if (quantity <= 0) quantity = 1;

            var existing = _cart.FirstOrDefault(x => x.ProductId == product.Id);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                _cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price ?? 0,
                    Quantity = quantity
                });
            }
            UpdateTotal();
            txtQuantity.Text = "1";
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as CartItem;
            if (item != null)
            {
                _cart.Remove(item);
                UpdateTotal();
            }
        }

        private void ClearCart_Click(object sender, RoutedEventArgs e)
        {
            _cart.Clear();
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            txtTotal.Text = _cart.Sum(x => x.Total).ToString("C");
        }

        private void SubmitOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                string.IsNullOrWhiteSpace(txtCustomerPhone.Text) ||
                string.IsNullOrWhiteSpace(txtCustomerAddress.Text))
            {
                MessageBox.Show("Заполните все данные получателя!");
                return;
            }

            decimal total = _cart.Sum(x => x.Total);
            string payment = (cmbPayment.SelectedItem as ComboBoxItem)?.Content.ToString();

            // Сохраняем заказ
            var order = new Orders
            {
                OrderNumber = "ORD-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                UserId = _userId,
                OrderDate = DateTime.Now,
                TotalAmount = total,
                PaymentMethod = payment,
                CustomerName = txtCustomerName.Text,
                CustomerPhone = txtCustomerPhone.Text,
                CustomerAddress = txtCustomerAddress.Text,
                Status = "Оплачен"
            };
            AppConnect.modelOdb.Orders.Add(order);
            AppConnect.modelOdb.SaveChanges();

            // Сохраняем позиции и списываем товары
            foreach (var item in _cart)
            {
                var orderItem = new OrderItems
                {
                    OrderId = order.Id,
                    ProductName = item.Name,
                    Quantity = item.Quantity,
                    Price = item.Price,
                    Total = item.Total
                };
                AppConnect.modelOdb.OrderItems.Add(orderItem);

                var product = AppConnect.modelOdb.Products.Find(item.ProductId);
                if (product != null)
                {
                    product.Quantity = (product.Quantity ?? 0) - item.Quantity;
                }
            }
            AppConnect.modelOdb.SaveChanges();

            // Начисляем баллы
            var user = AppConnect.modelOdb.Users.Find(_userId);
            if (user != null)
            {
                user.Points = (user.Points ?? 0) + (int)(total / 100);
                AppConnect.modelOdb.SaveChanges();
            }

            MessageBox.Show($"Заказ оформлен!\nСумма: {total:C}\nНомер заказа: {order.OrderNumber}",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            // Показываем чек с QR-кодом
            // Вместо List<CartItem> используй ObservableCollection<CartItem>
            var receiptWindow = new ReceiptWindow(order.OrderNumber, total, _cart);
            receiptWindow.ShowDialog();

            ClearCart_Click(null, null);
            LoadProducts();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainFrame.Navigate(new PageTasks(
                AppConnect.modelOdb.Users.Find(_userId).Id,
                AppConnect.modelOdb.Users.Find(_userId).Role,
                AppConnect.modelOdb.Users.Find(_userId).FullName,
                AppConnect.modelOdb.Users.Find(_userId).Points ?? 0));
        }
    }
}
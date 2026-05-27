using System;
using System.Linq;
using System.Windows;
using WarehouseAppEF.ApplicationData;

namespace WarehouseAppEF
{
    public partial class AddProductWindow : Window
    {
        private int? _productId;
        private bool _isEdit;

        public AddProductWindow(int? productId = null)
        {
            InitializeComponent();
            _productId = productId;
            _isEdit = productId.HasValue;

            LoadCategories();
            LoadStatuses();

            if (_isEdit)
            {
                TitleText.Text = "Редактирование товара";
                LoadProductData();
            }
        }

        private void LoadCategories()
        {
            var categories = AppConnect.modelOdb.Categories.ToList();
            cmbCategory.ItemsSource = categories;
            cmbCategory.DisplayMemberPath = "Name";
            cmbCategory.SelectedValuePath = "Id";
            if (categories.Any()) cmbCategory.SelectedIndex = 0;
        }

        private void LoadStatuses()
        {
            var statuses = AppConnect.modelOdb.Statuses.ToList();
            cmbStatus.ItemsSource = statuses;
            cmbStatus.DisplayMemberPath = "Name";
            cmbStatus.SelectedValuePath = "Id";
            if (statuses.Any()) cmbStatus.SelectedIndex = 0;
        }

        private void LoadProductData()
        {
            var product = AppConnect.modelOdb.Products.FirstOrDefault(p => p.Id == _productId);
            if (product != null)
            {
                txtName.Text = product.Name;
                txtArticle.Text = product.Article;
                txtWeight.Text = product.Weight.ToString();
                txtQuantity.Text = product.Quantity.ToString();
                txtPrice.Text = product.Price.ToString();
                txtCertificate.Text = product.CertificateCode;

                if (product.CategoryId.HasValue)
                    cmbCategory.SelectedValue = product.CategoryId.Value;
                if (product.StatusId.HasValue)
                    cmbStatus.SelectedValue = product.StatusId.Value;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите название товара!");
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
                {
                    MessageBox.Show("Введите корректную цену!");
                    return;
                }

                int quantity = int.TryParse(txtQuantity.Text, out int q) ? q : 0;
                decimal weight = decimal.TryParse(txtWeight.Text, out decimal w) ? w : 0;

                if (_isEdit)
                {
                    var product = AppConnect.modelOdb.Products.FirstOrDefault(p => p.Id == _productId);
                    if (product != null)
                    {
                        product.Name = txtName.Text;
                        product.Article = txtArticle.Text;
                        product.Weight = weight;
                        product.Quantity = quantity;
                        product.Price = price;
                        product.CertificateCode = txtCertificate.Text;
                        product.CategoryId = cmbCategory.SelectedValue as int?;
                        product.StatusId = cmbStatus.SelectedValue as int?;
                    }
                }
                else
                {
                    var newProduct = new Products
                    {
                        Name = txtName.Text,
                        Article = txtArticle.Text,
                        Weight = weight,
                        Quantity = quantity,
                        Price = price,
                        CertificateCode = txtCertificate.Text,
                        CategoryId = cmbCategory.SelectedValue as int?,
                        StatusId = cmbStatus.SelectedValue as int?,
                        MinStock = 5
                    };
                    AppConnect.modelOdb.Products.Add(newProduct);
                }

                AppConnect.modelOdb.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
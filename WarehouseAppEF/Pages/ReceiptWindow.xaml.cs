using QRCoder;
using System;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using WarehouseAppEF.Pages;

namespace WarehouseAppEF
{
    public partial class ReceiptWindow : Window
    {
        public ReceiptWindow(string orderNumber, decimal total, ObservableCollection<CartItem> items)
        {
            InitializeComponent();
            txtOrderNumber.Text = $"Заказ №: {orderNumber}";
            txtDate.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            txtTotal.Text = total.ToString("C");
            itemsControl.ItemsSource = items;

            GenerateQRCode(orderNumber, total);
        }

        private void GenerateQRCode(string orderNumber, decimal total)
        {
            try
            {
                string paymentData = $"Заказ: {orderNumber}\nСумма: {total:C}";

                using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                {
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(paymentData, QRCodeGenerator.ECCLevel.Q);
                    using (QRCode qrCode = new QRCode(qrCodeData))
                    {
                        using (Bitmap qrBitmap = qrCode.GetGraphic(20))
                        {
                            using (MemoryStream ms = new MemoryStream())
                            {
                                qrBitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                                ms.Position = 0;
                                BitmapImage bitmapImage = new BitmapImage();
                                bitmapImage.BeginInit();
                                bitmapImage.StreamSource = ms;
                                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                                bitmapImage.EndInit();
                                imgQRCode.Source = bitmapImage;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"QR Error: {ex.Message}");
                imgQRCode.Visibility = Visibility.Collapsed;
            }
        }

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                MessageBox.Show("Чек отправлен на печать!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
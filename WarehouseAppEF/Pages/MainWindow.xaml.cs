using System.Windows;
using WarehouseAppEF.Pages;

namespace WarehouseAppEF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new PageLogin());
        }
    }
}
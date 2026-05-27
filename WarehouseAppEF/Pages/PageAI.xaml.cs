using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WarehouseAppEF.ApplicationData;

namespace WarehouseAppEF.Pages
{
    public partial class PageAI : Page
    {
        public PageAI()
        {
            InitializeComponent();
            AddMessage("🤖 Привет! Я AI помощник по складу. Задай вопрос.", false);
        }

        private void AddMessage(string text, bool isUser)
        {
            Dispatcher.Invoke(() =>
            {
                var border = new Border
                {
                    Background = isUser ? System.Windows.Media.Brushes.LightBlue : System.Windows.Media.Brushes.LightGray,
                    Margin = new Thickness(0, 5, 0, 5),
                    Padding = new Thickness(10, 5, 10, 5),
                    HorizontalAlignment = isUser ? HorizontalAlignment.Right : HorizontalAlignment.Left
                };
                var textBlock = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, MaxWidth = 350 };
                border.Child = textBlock;
                ChatPanel.Children.Add(border);
                ChatScrollViewer.ScrollToBottom();
            });
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string question = txtQuestion.Text.Trim();
            if (string.IsNullOrEmpty(question)) return;

            AddMessage(question, true);
            txtQuestion.Clear();

            string answer = await YandexGPT.SendMessageAsync(question);
            AddMessage(answer, false);
        }

        private void txtQuestion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendButton_Click(null, null);
            }
        }

        private void QuickQuestion_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                txtQuestion.Text = button.Content.ToString();
                SendButton_Click(null, null);
            }
        }
    }
}
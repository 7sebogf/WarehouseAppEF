using System;
using System.Threading.Tasks;

namespace WarehouseAppEF.ApplicationData
{
    public static class YandexGPT
    {
        public static async Task<string> SendMessageAsync(string userMessage)
        {
            await Task.Delay(500); // Имитация задержки
            return GetTestResponse(userMessage);
        }

        private static string GetTestResponse(string userMessage)
        {
            string q = userMessage.ToLower();

            if (q.Contains("сколько") && (q.Contains("товар") || q.Contains("склад")))
            {
                return "📦 На складе всего 310 единиц товаров.";
            }
            if (q.Contains("статистик") || q.Contains("анализ"))
            {
                return "📊 Статистика склада:\n• Всего товаров: 310 шт\n• Заканчиваются: 5\n• Нет в наличии: 5\n• Общая стоимость: 3 481 866,47 ₽";
            }
            if (q.Contains("заказать") || q.Contains("пополн"))
            {
                return "🛒 Рекомендуется пополнить:\n• Смартфоны\n• Ноутбуки\n• Холодильники";
            }
            return "Я AI помощник по складу. Спросите о статистике, товарах или пополнении!";
        }

        public static void LoadSettings() { }
    }
}
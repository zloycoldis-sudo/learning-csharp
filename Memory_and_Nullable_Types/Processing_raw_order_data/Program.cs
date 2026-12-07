using System;
using System.Threading;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
namespace ConsoleApp
{
    class Program
    {
        static List<string> productPrices = [];
        static List<decimal> priceCheck = [];
        static string? promoCode = "BlackFriday26";
        static decimal discount = 0.26m;
        static bool isPromoCodeValid = false;
        static DateTime? time = null;
        static void ReadCheck()
        {
            int iterator = 0;
            while(true)
            {
                ReadProductInfo(iterator);
                ReadPriceInfo(iterator);
                do
                {
                    Console.Clear();
                    Console.Write("\nДодати ще товар? (y/n): ");
                    char answer = char.ToLower(Console.ReadKey().KeyChar);
                    if (answer == 'n') return;
                    if (answer == 'y') break;
                }
                while(true);
                iterator++;
            }
        }
        static void ReadProductInfo(int iterator)
        {
            Console.Clear();
            Console.Write($"Введіть назву {iterator + 1}-го товару: ");
            string? inputUser = Console.ReadLine();
            string productName = string.IsNullOrWhiteSpace(inputUser) ? "Назва відсутня" : inputUser.Trim();
            productPrices.Add(productName);
        }
        static void ReadPriceInfo(int iterator)
        {
            Console.Clear();
            Console.Write($"Введіть ціну {iterator + 1}-го товару \"{productPrices[iterator]}\": ");
            string? inputUser = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(inputUser) || !decimal.TryParse(inputUser, out decimal price) || price <= 0)
            {
                price = 0;
            }
            priceCheck.Add(price);
        }
        static void DiscountCheck()
        {
            do
            {
                Console.Clear();
                Console.Write("Введіть актуальний промокод (або пропустіть): ");
                string? inputUser = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(inputUser))
                {
                    promoCode = null;
                    discount = 0;
                    isPromoCodeValid = false;
                    break;
                }
                else if (promoCode != null && string.Equals(inputUser.Trim(), promoCode, StringComparison.OrdinalIgnoreCase))
                {
                    isPromoCodeValid = true;
                    break;
                }
                else ShowError("Промокод не дійсний. Спробуйте ще раз.");
            }
            while(true);
        }
        static void PaymentDate()
        {
            do
            {
                Console.Clear();
                Console.Write("Введіть дату оплати (формат: рррр-мм-дд-гг-хх, або пропустіть): ");
                string? inputUser = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(inputUser)) time = null;
                else if (!DateTime.TryParseExact(inputUser, "yyyy-MM-dd-HH-mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                {
                    ShowError("Невірний формат дати. Спробуйте ще раз.");
                    continue;
                }
                else time = parsedDate;
                break;
            }
            while (true);
        }
        static void OutputCheck()
        {
            Console.Clear();
            for (int i = 0; i < productPrices.Count; i++)
            {
                Console.WriteLine($"Товар: {productPrices[i]} | Ціна: {priceCheck[i]:F2}");
            }
            decimal total = priceCheck.Sum();
            Console.WriteLine($"\nЗагальна вартість: {total:F2}");
            Console.WriteLine($"Промокод: {promoCode ?? "Відсутній"} | Знижка: {(isPromoCodeValid ? $"{discount * 100:F0}%" : "Відсутня")}");
            if (isPromoCodeValid) Console.WriteLine($"Загальна вартість зі знижкою: {(total * (1m - discount)):F2}");
            Console.WriteLine($"Дата оплати: {time?.ToString("yyyy-MM-dd-HH-mm") ?? "Не оплачено"}");
        }
        static void Main(string[] args)
        {
            CultureInfo customCulture = (CultureInfo)Thread.CurrentThread.CurrentCulture.Clone();
            customCulture.NumberFormat.NumberDecimalSeparator = ".";
            Thread.CurrentThread.CurrentCulture = customCulture;
            Console.WriteLine("\nРоздрукуйте чек.");
            ReadCheck();
            DiscountCheck();
            PaymentDate();
            OutputCheck();
        }
        static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
            Thread.Sleep(2000);
            Console.Clear();
        }
    }
}
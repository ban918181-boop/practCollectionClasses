using System;
using System.Collections.Generic;

namespace StoreApp
{
    // Класс товара
    class StoreItem
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }

        public StoreItem(string name, int quantity, double price)
        {
            // Проверка названия на пустоту
            if (string.IsNullOrWhiteSpace(name))
            {
                Name = "Без названия";
            }
            else
            {
                Name = name;
            }

            Quantity = quantity;
            Price = price;
        }

        // Метод подсчёта стоимости товара
        public double GetTotalPrice()
        {
            return Quantity * Price;
        }

        // Метод поиска по названию
        public bool NameContains(string text)
        {
            return Name.ToLower().Contains(text.ToLower());
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<StoreItem> store = new List<StoreItem>();

            Console.Write("Введите количество товаров: ");
            int count = int.Parse(Console.ReadLine());

            Console.WriteLine();

            // Ввод товаров пользователем
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"Товар #{i + 1}");

                Console.Write("Название: ");
                string name = Console.ReadLine();

                Console.Write("Количество: ");
                int quantity = int.Parse(Console.ReadLine());

                Console.Write("Цена: ");
                double price = double.Parse(Console.ReadLine());

                store.Add(new StoreItem(name, quantity, price));
                Console.WriteLine();
            }

            // Вывод товаров
            Console.WriteLine("=== Список товаров ===");
            foreach (var item in store)
            {
                Console.WriteLine($"{item.Name} | Кол-во: {item.Quantity} | Цена: {item.Price}");
            }

            Console.WriteLine();

            // --- Работа со строками ---
            Console.WriteLine("=== Работа со строками ===");
            string sampleName = store[0].Name;

            Console.WriteLine("Название товара: " + sampleName);

            // Length
            Console.WriteLine("Длина строки: " + sampleName.Length);

            // ToUpper / ToLower
            Console.WriteLine("В верхнем регистре: " + sampleName.ToUpper());
            Console.WriteLine("В нижнем регистре: " + sampleName.ToLower());

            // Contains
            Console.WriteLine("Содержит 'а': " + sampleName.Contains("а"));

            // Replace
            string replaced = sampleName.Replace("а", "@");
            Console.WriteLine("После Replace: " + replaced);

            // Split
            string[] parts = sampleName.Split(' ');
            Console.WriteLine("Split по пробелу:");
            foreach (var part in parts)
            {
                Console.WriteLine(part);
            }

            // Substring
            if (sampleName.Length >= 3)
            {
                Console.WriteLine("Substring (первые 3 символа): " + sampleName.Substring(0, 3));
            }

            Console.WriteLine();

            // --- Поиск товара ---
            Console.WriteLine("=== Поиск товара ===");
            Console.Write("Введите текст для поиска: ");
            string searchText = Console.ReadLine();

            bool found = false;
            foreach (var item in store)
            {
                if (item.NameContains(searchText))
                {
                    Console.WriteLine("Найден товар: " + item.Name);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Товары не найдены.");
            }

            Console.WriteLine();

            // --- Подсчёт общей стоимости ---
            Console.WriteLine("=== Подсчёт общей стоимости ===");
            double totalSum = 0;
            foreach (var item in store)
            {
                totalSum += item.GetTotalPrice();
            }

            Console.WriteLine("Общая стоимость всех товаров: " + totalSum + " руб.");

            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
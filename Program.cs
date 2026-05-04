namespace ZooManagementApp;

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        // Включаем поддержку UTF-8 для корректного отображения кириллицы
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        string dbPath = "zoo.db";
        string zooCsv = "zoo.csv";
        string animalCsv = "animal.csv";

        // Проверка наличия CSV-файлов
        if (!File.Exists(zooCsv))
        {
            Console.WriteLine($"Файл {zooCsv} не найден!");
            return;
        }

        if (!File.Exists(animalCsv))
        {
            Console.WriteLine($"Файл {animalCsv} не найден!");
            return;
        }

        var db = new DatabaseManager(dbPath);
        db.ImportFromCsv(zooCsv, animalCsv);

        var report = new ReportBuilder(db);

        while (true)
        {
            Console.WriteLine("\n=== МЕНЮ ===");
            Console.WriteLine("1. Показать все зоопарки");
            Console.WriteLine("2. Показать всех животных");
            Console.WriteLine("3. Животные по зоопарку");
            Console.WriteLine("4. Средняя масса животных");
            Console.WriteLine("5. Самое тяжёлое животное");
            Console.WriteLine("6. Количество животных по зоопаркам");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт: ");

            string? input = Console.ReadLine();

            if (string.IsNullOrEmpty(input))
                continue;

            switch (input)
            {
                case "1":
                    report.PrintAllZoos();
                    break;
                case "2":
                    report.PrintAllAnimals();
                    break;
                case "3":
                    Console.Write("Введите ID зоопарка: ");
                    string? zooInput = Console.ReadLine();
                    if (int.TryParse(zooInput, out int zooId))
                        report.PrintAnimalsByZoo(zooId);
                    else
                        Console.WriteLine("Некорректный ID");
                    break;
                case "4":
                    report.PrintAverageWeight();
                    break;
                case "5":
                    report.PrintHeaviestAnimal();
                    break;
                case "6":
                    report.PrintZooAnimalCount();
                    break;
                case "0":
                    Console.WriteLine("До свидания!");
                    return;
                default:
                    Console.WriteLine("Неверный пункт меню");
                    break;
            }
        }
    }
}
namespace ZooManagementApp;

using System;
using System.Collections.Generic;
using System.Linq;

public class ReportBuilder
{
    private readonly DatabaseManager _db;

    public ReportBuilder(DatabaseManager db)
    {
        _db = db;
    }

    public void PrintAllZoos()
    {
        var zoos = _db.GetAllZoos();
        Console.WriteLine("\n=== ЗООПАРКИ ===");
        foreach (var zoo in zoos)
            Console.WriteLine(zoo);
    }

    public void PrintAllAnimals()
    {
        var animals = _db.GetAllAnimals();
        Console.WriteLine("\n=== ЖИВОТНЫЕ ===");
        foreach (var animal in animals)
            Console.WriteLine(animal);
    }

    public void PrintAnimalsByZoo(int zooId)
    {
        var animals = _db.GetAllAnimals()
            .Where(a => a.ZooId == zooId)
            .ToList();

        var zoo = _db.GetAllZoos()
            .FirstOrDefault(z => z.Id == zooId);

        Console.WriteLine($"\n=== ЖИВОТНЫЕ В ЗООПАРКЕ: {zoo?.Name ?? "Неизвестно"} ===");
        foreach (var animal in animals)
            Console.WriteLine(animal);
    }

    public void PrintAverageWeight()
    {
        var animals = _db.GetAllAnimals();
        if (animals.Count == 0)
        {
            Console.WriteLine("\nНет данных о животных");
            return;
        }

        var avg = animals.Average(a => a.WeightKg);
        Console.WriteLine($"\nСредняя масса животных: {avg:F2} кг");
    }

    public void PrintHeaviestAnimal()
    {
        var animals = _db.GetAllAnimals();
        if (animals.Count == 0)
        {
            Console.WriteLine("\nНет данных о животных");
            return;
        }

        var heaviest = animals.OrderByDescending(a => a.WeightKg).First();
        Console.WriteLine($"\nСамое тяжёлое животное: {heaviest}");
    }

    public void PrintZooAnimalCount()
    {
        var animals = _db.GetAllAnimals();
        var zoos = _db.GetAllZoos();

        Console.WriteLine("\n=== КОЛИЧЕСТВО ЖИВОТНЫХ ПО ЗООПАРКАМ ===");
        foreach (var zoo in zoos)
        {
            var count = animals.Count(a => a.ZooId == zoo.Id);
            Console.WriteLine($"{zoo.Name}: {count}");
        }
    }
}
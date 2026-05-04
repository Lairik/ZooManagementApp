namespace ZooManagementApp;

using System;

/// <summary>
/// Животное
/// </summary>
public class Animal
{
    public int Id { get; set; }
    public int ZooId { get; set; }
    public string Name { get; set; }

    private double _weight;

    /// <summary>
    /// Масса животного
    /// </summary>
    public double WeightKg
    {
        get => _weight;
        set
        {
            if (value < 0)
                throw new ArgumentException(
                    "Масса не может быть отрицательной");
            _weight = value;
        }
    }

    public Animal(int id, int zooId, string name, double weightKg)
    {
        Id = id;
        ZooId = zooId;
        Name = name;
        WeightKg = weightKg;
    }

    public Animal() : this(0, 0, "", 0) { }

    public override string ToString()
    {
        return $"[{Id}] {Name}, zoo={ZooId}, {WeightKg} кг";
    }
}
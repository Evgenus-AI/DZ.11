using System;

// Пользовательский атрибут
[AttributeUsage(AttributeTargets.Class)]
class BuildingDeveloperAttribute : Attribute
{
    private string developer;
    private string organization;

    public BuildingDeveloperAttribute(string developer, string organization)
    {
        this.developer = developer;
        this.organization = organization;
    }

    public string Developer
    {
        get { return developer; }
    }

    public string Organization
    {
        get { return organization; }
    }
}

// Применяем атрибут к классу Building
[BuildingDeveloper("Евген", "КФУ")]
class Building
{
    private static int nextNumber = 1;

    private int number;
    private double height;
    private int floors;
    private int apartments;
    private int entrances;

    public Building()
    {
        number = nextNumber++;
    }

    public int Number
    {
        get { return number; }
    }

    public double Height
    {
        get { return height; }
        set { height = value; }
    }

    public int Floors
    {
        get { return floors; }
        set { floors = value; }
    }

    public int Apartments
    {
        get { return apartments; }
        set { apartments = value; }
    }

    public int Entrances
    {
        get { return entrances; }
        set { entrances = value; }
    }

    public double GetFloorHeight()
    {
        return height / floors;
    }

    public int GetApartmentsPerEntrance()
    {
        return apartments / entrances;
    }

    public int GetApartmentsPerFloor()
    {
        return apartments / floors;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Домашнее задание 14.1. Атрибут разработчика здания");

        // Получаем атрибуты класса Building
        object[] attributes = typeof(Building).GetCustomAttributes(
            typeof(BuildingDeveloperAttribute), false);

        foreach (BuildingDeveloperAttribute attribute in attributes)
        {
            Console.WriteLine($"Разработчик: {attribute.Developer}");
            Console.WriteLine($"Организация: {attribute.Organization}");
        }
    }
}
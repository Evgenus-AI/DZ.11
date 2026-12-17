using System;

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

    // Уникальный номер только для чтения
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

    // Вычисление высоты этажа
    public double GetFloorHeight()
    {
        return height / floors;
    }

    // Количество квартир в подъезде
    public int GetApartmentsPerEntrance()
    {
        return apartments / entrances;
    }

    // Количество квартир на этаже здания
    public int GetApartmentsPerFloor()
    {
        return apartments / floors;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Домашнее задание 13.1. Свойства класса Building");

        Building building = new Building();

        building.Height = 30;
        building.Floors = 10;
        building.Apartments = 80;
        building.Entrances = 2;

        Console.WriteLine($"Номер здания: {building.Number}");
        Console.WriteLine($"Высота здания: {building.Height}");
        Console.WriteLine($"Количество этажей: {building.Floors}");
        Console.WriteLine($"Количество квартир: {building.Apartments}");
        Console.WriteLine($"Количество подъездов: {building.Entrances}");

        Console.WriteLine($"Высота этажа: {building.GetFloorHeight()}");
        Console.WriteLine($"Квартир в подъезде: {building.GetApartmentsPerEntrance()}");
        Console.WriteLine($"Квартир на этаже: {building.GetApartmentsPerFloor()}");
    }
}
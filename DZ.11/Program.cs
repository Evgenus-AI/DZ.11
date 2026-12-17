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

class Buildings
{
    private Building[] buildings = new Building[10];

    public Buildings()
    {
        // Создаем 10 зданий
        for (int i = 0; i < buildings.Length; i++)
        {
            buildings[i] = new Building();
        }
    }

    // Индексатор для поиска здания по его номеру
    public Building this[int number]
    {
        get
        {
            foreach (Building building in buildings)
            {
                if (building.Number == number)
                    return building;
            }

            throw new IndexOutOfRangeException("Здание не найдено");
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Домашнее задание 13.2. Индексатор зданий");

        Buildings buildings = new Buildings();

        buildings[3].Height = 30;
        buildings[3].Floors = 10;
        buildings[3].Apartments = 80;
        buildings[3].Entrances = 2;

        Building building = buildings[3];

        Console.WriteLine($"Номер здания: {building.Number}");
        Console.WriteLine($"Высота здания: {building.Height}");
        Console.WriteLine($"Количество этажей: {building.Floors}");
        Console.WriteLine($"Количество квартир: {building.Apartments}");
        Console.WriteLine($"Количество подъездов: {building.Entrances}");
    }
}
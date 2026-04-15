using System;

abstract class HouseBuilder
{
    public void BuildHouse()
    {
        BuildFoundation();
        BuildWalls();
        AddExtras();
        BuildRoof();
    }

    protected void BuildFoundation()
    {
        Console.WriteLine("Фундамент побудовано");
    }

    protected void BuildWalls()
    {
        Console.WriteLine("Стiни (2 поверхи) побудовано");
    }

    protected void BuildRoof()
    {
        Console.WriteLine("Дах побудовано");
    }

    protected abstract void AddExtras();
}


class HouseWithBalcony : HouseBuilder
{
    protected override void AddExtras()
    {
        Console.WriteLine("Додано балкон");
    }
}

class HouseWithGarage : HouseBuilder
{
    protected override void AddExtras()
    {
        Console.WriteLine("Додано гараж");
    }
}

class HouseWithAttic : HouseBuilder
{
    protected override void AddExtras()
    {
        Console.WriteLine("Додано мансарду");
    }
}

class HouseWithVeranda : HouseBuilder
{
    protected override void AddExtras()
    {
        Console.WriteLine("Додано веранду");
    }
}

// Main
class Program
{
    static void Main()
    {
        Console.WriteLine("Оберiть тип будинку:");
        Console.WriteLine("1 - Балкон");
        Console.WriteLine("2 - Гараж");
        Console.WriteLine("3 - Мансарда");
        Console.WriteLine("4 - Веранда");

        int choice = Convert.ToInt32(Console.ReadLine());

        HouseBuilder house;

        switch (choice)
        {
            case 1:
                house = new HouseWithBalcony();
                break;
            case 2:
                house = new HouseWithGarage();
                break;
            case 3:
                house = new HouseWithAttic();
                break;
            case 4:
                house = new HouseWithVeranda();
                break;
            default:
                Console.WriteLine("Невiрний вибiр");
                return;
        }

        Console.WriteLine("\nБудiвництво:");
        house.BuildHouse();

        Console.ReadKey();
    }
}
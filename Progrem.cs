using System;

class Food
{
    public string Name { get; set; }
    public int Nutrition { get; set; }

    public Food(string name, int nutrition)
    {
        Name = name;
        Nutrition = nutrition;
    }
}

class Toy
{
    public string Name { get; set; }
    public int Fun { get; set; }

    public Toy(string name, int fun)
    {
        Name = name;
        Fun = fun;
    }
}

class Status
{
    public int Hunger { get; set; }
    public int Fun { get; set; }
    public int Energy { get; set; }

    public Status()
    {
        Hunger = 50;
        Fun = 50;
        Energy = 100;
    }

    public void DisplayStatus()
    {
        Console.WriteLine($"Hunger: {Hunger}/100");
        Console.WriteLine($"Fun: {Fun}/100");
        Console.WriteLine($"Energy: {Energy}/100");
    }
}

class Pet
{
    public string Name { get; set; }
    public string Species { get; set; }
    public Status Status { get; set; }

    public Pet(string name, string species)
    {
        Name = name;
        Species = species;
        Status = new Status();
    }

    public void Feed(Food food)
    {
        Status.Hunger = Math.Max(0, Status.Hunger - food.Nutrition);
        Console.WriteLine($"{Name} ate {food.Name}!");
    }

    public void Play(Toy toy)
    {
        if (Status.Energy >= 10)
        {
            Status.Fun = Math.Min(100, Status.Fun + toy.Fun);
            Status.Energy = Math.Max(0, Status.Energy - 10);
            Console.WriteLine($"{Name} played with {toy.Name}!");
        }
        else
        {
            Console.WriteLine($"{Name} is too tired to play.");
        }
    }

    public void PassTime()
    {
        Status.Hunger = Math.Min(100, Status.Hunger + 10);
        Status.Fun = Math.Max(0, Status.Fun - 10);
        Status.Energy = Math.Min(100, Status.Energy + 15);
        Console.WriteLine("Time has passed.");
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"\nPet: {Name}");
        Console.WriteLine($"Species: {Species}");
        Status.DisplayStatus();
    }
}

class Program
{
    static void Main()
    {
        // Create food and toys
        Food food1 = new Food("Pet Food", 30);
        Toy toy1 = new Toy("Ball", 25);

        // Create a pet
        Pet pet1 = new Pet("Max", "Dog");

        // Display initial information
        Console.WriteLine("Initial Pet Information:");
        pet1.DisplayInfo();

        Console.WriteLine("\nFeeding the pet:");
        pet1.Feed(food1);
        pet1.DisplayInfo();

        Console.WriteLine("\nPlaying with the pet:");
        pet1.Play(toy1);
        pet1.DisplayInfo();

        Console.WriteLine("\nAfter some time:");
        pet1.PassTime();
        pet1.DisplayInfo();
    }
}

using System;
using System.Collections.Generic;

public class Detail
{
    public string name;
    public int weight;
    public Detail(string name, int weight)
    {
        this.name = name;
        this.weight = weight;
    }
    public void print()
    {
        Console.WriteLine("деталь: {0}, вес: {1}", name, weight);
    }
}

public class Unit
{
    public string name;
    public List<Detail> details;
    public List<Unit> units;

    public Unit(string name)
    {
        this.name = name;
        details = new List<Detail>();
        units = new List<Unit>();
    }
    public void add_detail(Detail detail)
    {
        details.Add(detail);
    }
    public void add_unit(Unit unit)
    {
        units.Add(unit);
    }
    public void print()
    {
        Console.WriteLine("узел: {0},  сколько деталей: {1}, узлов: {2}", name, details.Count, units.Count);
    }
}

public class Mehanism : Unit
{
    public string type;
    public Mehanism(string name, string type) : base(name)
    {
        this.type = type;
    }
    public new void print()
    {
        Console.WriteLine("механизм: {0}, тип: {1}", name, type); 
    }
}

public class Product : Unit
{
    public string articul;
    public Product(string name, string articul) : base(name)
    {
        this.articul = articul;
    }
    public new void print()
    {
        Console.WriteLine("товар: {0}, артикул: {1}", name, articul);
    }
}


namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Detail bolt = new Detail("болтик", 10);
            Detail screw = new Detail("гайка", 5);

            bolt.print();
            screw.print();

            Unit wheel = new Unit("колесо");
            wheel.add_detail(bolt);
            wheel.add_detail(screw);

            wheel.print();

            Mehanism transmission = new Mehanism("трансмиссия", "механическая");
            transmission.add_unit(wheel);

            transmission.print();

            Product bicycle = new Product("велосипед", "s0195901");
            bicycle.add_unit(transmission);

            bicycle.print();
        }
    }
}

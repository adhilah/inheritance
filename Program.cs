using System;

class Aminal
{
    public string name;
    public int age;
    public void Speak()
    {
        Console.WriteLine("Name: "+name);
        Console.WriteLine("Age: "+age);
    }
}

class Dog : Aminal
{
    public string breed;
}

class Cat : Aminal
{
    public void Meow()
    {
        Console.WriteLine("Meow");
    }
}

class Program
{
    static void Main()
    {
        
        Dog d = new Dog();
        d.name = "john";
        d.age = 4;
        d.breed = "Labrador";
        d.Speak();

        Cat c = new Cat(); 
        c.name = "lilli";
        c.age = 2;
        c.Speak();
        c.Meow();
    }
}
using System;

class Animal
{
    public virtual string Sound() => "...";
}

class Dog : Animal
{
    public override string Sound()
    {
        Func<string> sound = () => Extracted();
        return sound();
    }

    private string Extracted() => base.Sound() + "woof";
}

class Program
{
    static void Main()
    {
        if (new Dog().Sound() != "...woof")
        {
            throw new Exception("The dog should say ...woof.");
        }
    }
}

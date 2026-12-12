using System;

class Animal
{
    public virtual string Sound() => "...";
}

class Dog : Animal
{
    public override string Sound()
    {
        Func<string> sound = () => /*[*/base.Sound() + "woof"/*]*/;
        return sound();
    }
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

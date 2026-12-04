using System;

class Program
{
    static void Main() => Console.WriteLine(App.Inner.Source.Use(new Model.Bag()));
}

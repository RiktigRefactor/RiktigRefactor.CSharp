using System;

record Shape;

record Circle : Shape;

class Program
{
    static int Total() => 1;

    static void Main() => Console.WriteLine(new Circle() == new Circle() ? Total() : 0);
}

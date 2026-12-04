using System;

record Shape;

record Circle : Shape;

class Program
{
    static int /*|*/Count() => 1;

    static void Main() => Console.WriteLine(new Circle() == new Circle() ? Count() : 0);
}

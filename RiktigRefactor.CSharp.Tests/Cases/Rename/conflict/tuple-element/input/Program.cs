using System;

class Program
{
    static (int /*|*/width, int height) Size() => (2, 3);

    static void Main() => Console.WriteLine(Size().width * Size().height);
}

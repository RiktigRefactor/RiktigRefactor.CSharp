using System;

readonly record struct Money(int Cents, string Currency);

struct Line
{
    public Money Price;
    public int Quantity;
    public string Note { get; set; }
}

static unsafe class Kept
{
    static int* pointer;

    public static void Keep(ref int number)
    {
        fixed (int* address = &number)
            pointer = address;
    }

    public static void SetThroughPointer() => *pointer = 99;
}

class Program
{
    static void Main()
    {
        int other = 1;
        Kept.Keep(ref other);
        Money price = new Money(250, "EUR");
        Line line = new Line { Price = price, Quantity = 2 };
        line.Quantity += 1;
        line.Note = line.Quantity + " pieces";
        string text = ((Func<Line, Money, string>)(static (line, price) =>
        {
            Kept.SetThroughPointer();
            int cents = line.Price.Cents * line.Quantity;
            string text = price == line.Price ? cents + price.Currency : price.ToString();
            return text;
        }))(line, price);
        Console.WriteLine($"{text} {line.Note} {other}");
        if (text != "750EUR" || other != 99)
            throw new Exception(text + other);
    }
}

using System;

readonly struct Pixel : IEquatable<Pixel>
{
    public float X { get; }
    public float Y { get; }

    public Pixel(float x, float y)
    {
        X = x;
        Y = y;
    }

    public Pixel(double x, double y)
        : this((float)x, (float)y)
    {
    }

    public float Length => MathF.Sqrt((X * X) + (Y * Y));

    public Pixel WithOffset(float dx, float dy) => new Pixel(X + dx, Y + dy);

    public bool Equals(Pixel other) => X == other.X && Y == other.Y;

    public override bool Equals(object other) => other is Pixel pixel && Equals(pixel);

    public override int GetHashCode() => HashCode.Combine(X, Y);

    public override string ToString() => $"({X}, {Y}) {Length}";

    public static Pixel operator +(Pixel left, Pixel right) => left.WithOffset(right.X, right.Y);
}

struct Box(Pixel corner, float size)
{
    int moves;

    public float Size
    {
        get => size;
        set => size = Math.Max(value, 0);
    }

    public void Move(Pixel by)
    {
        corner += by;
        moves++;
    }

    public override readonly string ToString() => string.Join(" ", corner.ToString(), size.ToString(), moves.ToString());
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
        Pixel start = new Pixel(1.0, 2.0);
        Box box = new Box(start, 5);
        box.Move(start);
        box.Size -= 1;
        string text = ((Func<Pixel, Box, string>)(static (start, box) =>
        {
            Kept.SetThroughPointer();
            Pixel end = start + start.WithOffset(1, 2);
            string text = end + "; " + box.ToString();
            return text;
        }))(start, box);
        Console.WriteLine($"{text} {other}");
        if (text != "(3, 6) 6.708204; (2, 4) 4.472136 4 1" || other != 99)
            throw new Exception(text + other);
    }
}

using System;

struct Point
{
    public int X;

    public void Move() => X++;
}

class Program
{
    static void Main()
    {
        var point = new Point();
        /*[*/point/*]*/.Move();
        if (point.X != 1)
        {
            throw new Exception("Expected 1.");
        }
    }
}

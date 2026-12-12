readonly struct Point
{
    readonly int _x;

    public int X
    {
        get => this._x;
        init
        {
            var half = /*[*/value / 2/*]*/;
            this._x = half * 2;
        }
    }
}

class Program
{
    static void Main()
    {
        if (new Point { X = 5 }.X != 4)
        {
            throw new System.Exception("X should be 4.");
        }
    }
}

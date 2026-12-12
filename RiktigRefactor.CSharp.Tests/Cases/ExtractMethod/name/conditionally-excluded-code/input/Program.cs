class Program
{
    static int Twice(int value)
    {
        return /*[*/value * 2/*]*/;
    }
}

class Start
{
    static void Main()
    {
#if LEGACY
        System.Console.WriteLine(Scale(1));
#endif
    }
}

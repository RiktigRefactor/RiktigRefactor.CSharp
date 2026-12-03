class Program
{
    static bool Over(int value)
    {
        var Limit = 3;
        return value > Limit + /*[*/10/*]*/;
    }

    static void Main()
    {
        if (!Over(14) || Over(13))
        {
            throw new System.Exception("Over should be true only above 13.");
        }
    }
}

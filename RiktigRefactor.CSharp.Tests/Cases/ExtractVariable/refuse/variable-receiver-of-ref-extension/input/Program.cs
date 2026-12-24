static class Counting
{
    extension(ref int number)
    {
        public int Increase() => ++number;
    }
}

class Program
{
    static void Main()
    {
        var count = 1;
        /*[*/count/*]*/.Increase();
        if (count != 2)
        {
            throw new System.Exception("The extension changes the variable.");
        }
    }
}

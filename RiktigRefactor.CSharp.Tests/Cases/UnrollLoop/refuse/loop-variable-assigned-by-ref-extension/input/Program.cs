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
        var runs = 0;
        /*|*/for (var i = 0; i < 4; i++)
        {
            i.Increase();
            runs++;
        }

        if (runs != 2)
        {
            throw new System.Exception("Each iteration skips a number.");
        }
    }
}

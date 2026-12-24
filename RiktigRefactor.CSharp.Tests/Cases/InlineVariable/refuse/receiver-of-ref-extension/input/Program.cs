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
        var /*|*/copy = count;
        copy.Increase();
        if (count != 1)
        {
            throw new System.Exception("The extension changes the copy.");
        }
    }
}

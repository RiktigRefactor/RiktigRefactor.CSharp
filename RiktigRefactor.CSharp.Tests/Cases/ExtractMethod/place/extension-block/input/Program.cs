static class Numbers
{
    extension(int number)
    {
        public int Twice() => /*[*/number * 2/*]*/;
    }
}

class Program
{
    static void Main()
    {
        if (4.Twice() != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}

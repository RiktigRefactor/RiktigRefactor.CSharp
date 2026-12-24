class Program
{
    static int Biggest() => /*[*/int/*]*/.MaxValue;

    static void Main()
    {
        if (Biggest() != int.MaxValue)
        {
            throw new System.Exception("The result is not what it was.");
        }
    }
}

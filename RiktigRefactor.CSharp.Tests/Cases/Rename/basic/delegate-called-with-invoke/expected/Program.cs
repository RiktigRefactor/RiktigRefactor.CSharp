delegate int Operation(int number);

class Program
{
    static void Main()
    {
        Operation twice = number => 2 * number;
        if (twice.Invoke(3) != 6)
        {
            throw new System.Exception("Invoke must call the lambda.");
        }
    }
}

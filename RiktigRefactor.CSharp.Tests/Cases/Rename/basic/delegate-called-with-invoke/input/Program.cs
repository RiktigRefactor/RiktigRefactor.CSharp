delegate int /*|*/Change(int number);

class Program
{
    static void Main()
    {
        Change twice = number => 2 * number;
        if (twice.Invoke(3) != 6)
        {
            throw new System.Exception("Invoke must call the lambda.");
        }
    }
}

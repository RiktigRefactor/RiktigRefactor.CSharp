class Program
{
    static int count = 1;

    static int Next(in int current)
    {
        count++;
        return current;
    }

    static void Main()
    {
        var /*|*/current = count;
        var result = Next(current);
        if (result != 1)
        {
            throw new System.Exception("The parameter refers to the copy.");
        }
    }
}

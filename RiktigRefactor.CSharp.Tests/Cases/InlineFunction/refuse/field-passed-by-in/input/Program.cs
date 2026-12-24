class Program
{
    static int count = 1;

    static int Current() => count;

    static int Next(in int current)
    {
        count++;
        return current;
    }

    static void Main()
    {
        var result = Next(/*|*/Current());
        if (result != 1)
        {
            throw new System.Exception("The parameter refers to the returned value.");
        }
    }
}

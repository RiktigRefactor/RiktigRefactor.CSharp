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
        var result = Next(/*[*/count/*]*/);
        if (result != 2)
        {
            throw new System.Exception("The parameter refers to the field.");
        }
    }
}

class Program
{
    static int count = 1;

    static int Next() => ++count;

    static void Main()
    {
        var result = /*[*/count/*]*/.CompareTo(Next());
        if (result != 0)
        {
            throw new System.Exception("The receiver is read after the argument is evaluated.");
        }
    }
}

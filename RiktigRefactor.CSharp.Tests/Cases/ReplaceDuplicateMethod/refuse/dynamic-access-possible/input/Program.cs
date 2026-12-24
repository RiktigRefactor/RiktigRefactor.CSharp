class Program
{
    public int /*keep:|*/Double(int number) => number * 2;

    public int /*|*/Twice(int number) => number * 2;

    static void Main()
    {
        if (new Program().Twice(3) != 6)
        {
            throw new System.Exception("The call gives 6.");
        }

        dynamic program = new Program();
        int result = program.Twice(3);
        if (result != 6)
        {
            throw new System.Exception("The runtime finds the method: " + result);
        }
    }
}

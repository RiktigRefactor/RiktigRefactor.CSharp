class Program
{
    int size = 3;

    static System.Action /*|*/Writer(Program program) => () => System.Console.Write(program.size);

    static void Main()
    {
        var program = new Program();
        if (Writer(program) == Writer(program))
        {
            throw new System.Exception("Each delegate has its own target.");
        }
    }
}

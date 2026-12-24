class Program
{
    int size = 3;

    System.Action /*|*/Writer() => () => System.Console.Write(this.size);

    static void Main()
    {
        var program = new Program();
        if (program.Writer() != program.Writer())
        {
            throw new System.Exception("Both delegates belong to the same object.");
        }
    }
}

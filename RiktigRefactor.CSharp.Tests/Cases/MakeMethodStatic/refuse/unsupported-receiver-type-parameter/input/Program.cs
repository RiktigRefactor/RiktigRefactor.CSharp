class Program
{
    int /*|*/Size() => 3;

    static int Read<T>(T program)
        where T : Program
        => program.Size();

    static void Main()
    {
        if (Read(new Program()) != 3)
        {
            throw new System.Exception("The method gives the same as before.");
        }
    }
}

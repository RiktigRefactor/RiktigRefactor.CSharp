class Program
{
    int /*|*/Size() => 3;

    static void Main()
    {
        if (new Program().Size() != 3)
        {
            throw new System.Exception("The method gives the same as before.");
        }
    }
}

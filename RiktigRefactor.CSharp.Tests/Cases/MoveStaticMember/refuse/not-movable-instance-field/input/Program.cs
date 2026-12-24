static class Target
{
}

class Program
{
    int /*|*/size = 3;

    static void Main()
    {
        if (new Program().size != 3)
        {
            throw new System.Exception("The member gives the same as before.");
        }
    }
}

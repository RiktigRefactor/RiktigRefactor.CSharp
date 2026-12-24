static class Target
{
}

class Program
{
    static int /*|*/width = 1, height = 2;

    static void Main()
    {
        if (width + height != 3)
        {
            throw new System.Exception("The member gives the same as before.");
        }
    }
}

static class Target
{
}

class Program
{
    static void Main()
    {
        var /*|*/size = 3;
        if (size != 3)
        {
            throw new System.Exception("The member gives the same as before.");
        }
    }
}

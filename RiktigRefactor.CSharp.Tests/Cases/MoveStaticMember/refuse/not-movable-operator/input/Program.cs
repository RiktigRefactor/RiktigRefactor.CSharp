static class Target
{
}

class Program
{
    int size = 3;

    public static Program operator /*|*/+(Program program) => program;

    static void Main()
    {
        if ((+new Program()).size != 3)
        {
            throw new System.Exception("The member gives the same as before.");
        }
    }
}

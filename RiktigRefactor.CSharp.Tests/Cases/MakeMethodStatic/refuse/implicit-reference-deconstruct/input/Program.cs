class Program
{
    public void /*|*/Deconstruct(out int width, out int height)
    {
        width = 1;
        height = 2;
    }

    static void Main()
    {
        var (width, height) = new Program();
        if (width + height != 3)
        {
            throw new System.Exception("The method gives the same as before.");
        }
    }
}

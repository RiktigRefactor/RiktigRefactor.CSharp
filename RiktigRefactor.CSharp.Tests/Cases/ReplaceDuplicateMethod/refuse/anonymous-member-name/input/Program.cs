static class Show
{
    public static string /*keep:|*/Describe(int count) => new { count }.ToString()!;

    public static string /*|*/Render(int total) => new { total }.ToString()!;
}

class Program
{
    static void Main()
    {
        if (Show.Render(1) != "{ total = 1 }")
        {
            throw new System.Exception(Show.Render(1));
        }
    }
}

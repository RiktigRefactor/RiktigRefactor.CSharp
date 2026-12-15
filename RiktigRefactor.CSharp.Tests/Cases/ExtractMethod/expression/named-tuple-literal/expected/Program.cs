class Program
{
    static void Main()
    {
        int total = 3;
        string desc = "three";
        var t = Extracted(total, desc);
        if (t.a != 3 || t.b != "three")
        {
            throw new System.Exception("The tuple should keep its names and values.");
        }
    }

    private static (int a, string b) Extracted(int total, string desc) => (a: total, b: desc);
}

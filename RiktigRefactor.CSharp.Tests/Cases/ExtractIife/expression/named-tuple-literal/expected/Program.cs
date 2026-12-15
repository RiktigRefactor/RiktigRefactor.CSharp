class Program
{
    static void Main()
    {
        int total = 3;
        string desc = "three";
        var t = ((System.Func<int, string, (int a, string b)>)(static (total, desc) => (a: total, b: desc)))(total, desc);
        if (t.a != 3 || t.b != "three")
        {
            throw new System.Exception("The tuple should keep its names and values.");
        }
    }
}

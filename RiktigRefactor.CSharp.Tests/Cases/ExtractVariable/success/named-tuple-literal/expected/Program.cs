class Program
{
    static void Main()
    {
        int total = 3;
        string desc = "three";
        var pair = (a: total, b: desc);
        var t = pair;
        if (t.a != 3 || t.b != "three")
        {
            throw new System.Exception("The tuple should keep its names and values.");
        }
    }
}

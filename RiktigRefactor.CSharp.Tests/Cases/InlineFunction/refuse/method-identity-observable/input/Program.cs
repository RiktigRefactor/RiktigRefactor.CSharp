using System.Reflection;

class Program
{
    static string Name(int unused) => MethodBase.GetCurrentMethod()!.Name;

    static void Main()
    {
        var name = /*|*/Name(1);
        if (name != "Name")
        {
            throw new System.Exception($"Expected Name but got {name}.");
        }
    }
}

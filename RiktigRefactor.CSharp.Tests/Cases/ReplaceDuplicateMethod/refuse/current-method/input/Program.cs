using System.Reflection;

static class Ops
{
    public static string /*keep:|*/Which() => MethodBase.GetCurrentMethod()!.Name;

    public static string /*|*/Name() => MethodBase.GetCurrentMethod()!.Name;
}

class Program
{
    static void Main()
    {
        if (Ops.Name() != "Name")
        {
            throw new System.Exception("wrong method");
        }
    }
}

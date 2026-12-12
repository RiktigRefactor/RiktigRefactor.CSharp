using System.Runtime.CompilerServices;

ref struct Scope
{
    public static string DisposedBy = "";

    public void Dispose([CallerMemberName] string name = "") => DisposedBy = name;
}

class Order
{
    public void Run()
    {
        /*[*/using (new Scope())
        {
        }/*]*/
        if (Scope.DisposedBy != "Run")
        {
            throw new System.Exception($"Got {Scope.DisposedBy}.");
        }
    }
}

class Program
{
    static void Main() => new Order().Run();
}

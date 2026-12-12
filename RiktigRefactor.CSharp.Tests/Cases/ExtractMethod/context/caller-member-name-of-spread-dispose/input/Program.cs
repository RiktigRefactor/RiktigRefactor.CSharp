using System.Runtime.CompilerServices;

class Numbers
{
    public Enumerator GetEnumerator() => new();
}

ref struct Enumerator
{
    public static string DisposedBy = "";

    int current;

    public int Current => current;

    public bool MoveNext() => ++current <= 2;

    public void Dispose([CallerMemberName] string name = "") => DisposedBy = name;
}

class Order
{
    public void Run()
    {
        /*[*/int[] numbers = [.. new Numbers()];/*]*/
        if (numbers.Length != 2 || Enumerator.DisposedBy != "Run")
        {
            throw new System.Exception($"Got {Enumerator.DisposedBy}.");
        }
    }
}

class Program
{
    static void Main() => new Order().Run();
}

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

class Connection
{
    public static string ClosedFrom = "";

    public ValueTask DisposeAsync([CallerFilePath] string path = "")
    {
        ClosedFrom = path;
        return default;
    }
}

class Order
{
    public static async Task /*|*/Save()
    {
        await using var connection = new Connection();
    }
}

class Program
{
    static void Main()
    {
        Order.Save().Wait();
        if (!Connection.ClosedFrom.EndsWith("Program.cs"))
        {
            throw new Exception("Closed from " + Connection.ClosedFrom);
        }
    }
}

using System;
using System.Threading.Tasks;

class Resource : IAsyncDisposable
{
    public static string Log = "";

    public ValueTask DisposeAsync()
    {
        Log += "closed";
        return default;
    }
}

class Door
{
    public string /*|*/Close() => "shut";
}

class Program
{
    static async Task Main()
    {
        await using (new Resource())
        {
            Resource.Log += new Door().Close();
        }

        if (Resource.Log != "shutclosed")
        {
            throw new Exception($"Expected the door to shut first, but got {Resource.Log}.");
        }
    }
}

class Scaler
{
    int _factor = 2;

    public int Twice(int value)
    {
        return /*[*/value * this._factor/*]*/;
    }

    public static string Describe(dynamic thing)
    {
        try
        {
            return "scaled " + thing.Scale(1);
        }
        catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
        {
            return "nothing to call";
        }
    }
}

class Program
{
    static void Main()
    {
        var scaler = new Scaler();
        if (scaler.Twice(4) != 8 || Scaler.Describe(scaler) != "nothing to call")
        {
            throw new System.Exception("The results should be 8 and nothing to call.");
        }
    }
}

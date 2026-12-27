class Program
{
    static string Log = "";

    static string Say(string text) { Log += text; return text; }

    static int Read(string name) => throw new System.InvalidOperationException(name);

    static int Load(string text, int tax)
    {
        return tax + text.Length;
    }

    static void Main()
    {
        try
        {
            Load(Say("a"), Read("rates"));
            Say("b");
        }
        catch (System.InvalidOperationException exception)
        {
            Log += exception.Message;
        }
        
        Check(Log, "arates");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

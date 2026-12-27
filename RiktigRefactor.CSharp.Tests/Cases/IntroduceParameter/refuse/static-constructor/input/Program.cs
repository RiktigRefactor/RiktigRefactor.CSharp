class Program
{
    static string Log = "";

    static string Say(string text) { Log += text; return text; }

    static class Shop
    {
        static Shop() { Say("start "); }

        public static int Open()
        {
            return /*[*/Say("open").Length/*]*/;
        }
    }

    static void Main()
    {
        Shop.Open();
        Check(Log, "start open");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

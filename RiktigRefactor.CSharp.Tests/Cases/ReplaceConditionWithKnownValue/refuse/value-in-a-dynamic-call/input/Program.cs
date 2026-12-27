class Program
{
    static string Show(dynamic shop, bool isNew)
    {
        if (isNew)
        {
            return shop.Say(/*[*/isNew/*]*/);
        }

        return "";
    }

    public string Say(bool isNew) => "said " + isNew;

    static void Main()
    {
        Check(Show(new Program(), true), "said True");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

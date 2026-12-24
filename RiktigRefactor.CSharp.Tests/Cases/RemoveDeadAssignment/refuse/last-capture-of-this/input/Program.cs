class Program
{
    System.Action Make() => () =>
    {
        var /*|*/self = this;
    };

    static void Main()
    {
        if (new Program().Make() == new Program().Make())
        {
            throw new System.Exception("Each delegate has its own object.");
        }
    }
}

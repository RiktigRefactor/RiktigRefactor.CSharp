class Program
{
    int size = 3;

    public int /*|*/Twice() => this.size * 2;

    static void Main()
    {
        if (new Program().Twice() != 6)
        {
            throw new System.Exception("The call gives 6.");
        }

        var result = typeof(Program).GetMethod("Twice").Invoke(new Program(), null);
        if (!6.Equals(result))
        {
            throw new System.Exception("Reflection calls the method: " + result);
        }
    }
}

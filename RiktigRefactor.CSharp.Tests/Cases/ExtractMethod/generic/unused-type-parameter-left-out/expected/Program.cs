class Program
{
    static string Text(object value) => value.ToString()!;

    static string Describe<TKey, TValue>(TKey key, TValue value)
        where TKey : notnull
        where TValue : notnull
    {
        var text = Text(value);
        return Extracted<TKey>(key) + text;
    }

    private static string Extracted<TKey>(TKey key) where TKey : notnull => Text(key) + "=";

    static void Main()
    {
        if (Describe(1, "a") != "1=a")
        {
            throw new System.Exception("The description should be 1=a.");
        }
    }
}

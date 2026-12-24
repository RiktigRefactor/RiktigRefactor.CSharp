class CheckAttribute : System.Attribute
{
}

class Program
{
    [Check]
    public static int /*keep:|*/First() => 1;

    [Check]
    public static int /*|*/Second() => 1;

    static void Main()
    {
        var calls = 0;
        foreach (var method in typeof(Program).GetMethods())
        {
            if (method.IsDefined(typeof(CheckAttribute), false))
            {
                calls += (int)method.Invoke(null, null);
            }
        }

        if (calls + First() + Second() != 4)
        {
            throw new System.Exception("The framework calls both methods: " + calls);
        }
    }
}

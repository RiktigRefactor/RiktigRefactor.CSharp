class CheckAttribute : System.Attribute
{
}

class Program
{
    [Check]
    public static int /*|*/Six(Program program) => 6;

    static void Main()
    {
        foreach (var method in typeof(Program).GetMethods())
        {
            if (method.IsDefined(typeof(CheckAttribute), false) && !6.Equals(method.Invoke(null, new object[] { new Program() })))
            {
                throw new System.Exception("The framework calls the method.");
            }
        }

        if (Six(new Program()) != 6)
        {
            throw new System.Exception("The call gives 6.");
        }
    }
}

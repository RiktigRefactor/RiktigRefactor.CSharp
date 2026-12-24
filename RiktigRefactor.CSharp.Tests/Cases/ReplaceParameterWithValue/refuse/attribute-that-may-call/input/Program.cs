class CheckAttribute : System.Attribute
{
}

class Program
{
    [Check]
    public static int Twice(int /*|*/number) { return number * 2; }

    static void Main()
    {
        foreach (var method in typeof(Program).GetMethods())
        {
            if (method.IsDefined(typeof(CheckAttribute), false) && !6.Equals(method.Invoke(null, new object[] { 3 })))
            {
                throw new System.Exception("The framework calls the method.");
            }
        }

        if (Twice(3) != 6)
        {
            throw new System.Exception("The call gives 6.");
        }
    }
}

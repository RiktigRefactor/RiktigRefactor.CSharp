class CheckAttribute : System.Attribute
{
}

class Program
{
    [Check]
    public int /*|*/Six() => 6;

    static void Main()
    {
        foreach (var method in typeof(Program).GetMethods())
        {
            if (method.IsDefined(typeof(CheckAttribute), false) && !6.Equals(method.Invoke(new Program(), new object[] {  })))
            {
                throw new System.Exception("The framework calls the method.");
            }
        }

        if (new Program().Six() != 6)
        {
            throw new System.Exception("The call gives 6.");
        }
    }
}

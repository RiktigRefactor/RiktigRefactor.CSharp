class Program
{
    static string Describe(string name, int age)
    {
        bool loud = true;
        var text = name + ":" + age;
        return loud ? text.ToUpper() : text;
    }

    static void Main()
    {
        Check(Describe("ann", 3), "ANN:3");
        Check(Describe(name: "bob", age: 4), "BOB:4");
        Check(Describe("cy", age: 5), "CY:5");
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

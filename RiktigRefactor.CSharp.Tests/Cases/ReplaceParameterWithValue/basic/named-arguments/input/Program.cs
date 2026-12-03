class Program
{
    static string Describe(string name, int age, bool /*|*/loud)
    {
        var text = name + ":" + age;
        return loud ? text.ToUpper() : text;
    }

    static void Main()
    {
        Check(Describe("ann", 3, true), "ANN:3");
        Check(Describe(name: "bob", age: 4, true), "BOB:4");
        Check(Describe("cy", age: 5, true), "CY:5");
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

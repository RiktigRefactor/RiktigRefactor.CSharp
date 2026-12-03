class Program
{
    private const string Greeting = "Hello, ";
    static string Greet(string name) => Greeting + name;

    static void Main()
    {
        if (Greet("Ada") != "Hello, Ada")
        {
            throw new System.Exception("Greet should give Hello, Ada.");
        }
    }
}

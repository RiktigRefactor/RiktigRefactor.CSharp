class Program
{
    static string Greet(string name) => /*[*/"Hello, "/*]*/ + name;

    static void Main()
    {
        if (Greet("Ada") != "Hello, Ada")
        {
            throw new System.Exception("Greet should give Hello, Ada.");
        }
    }
}

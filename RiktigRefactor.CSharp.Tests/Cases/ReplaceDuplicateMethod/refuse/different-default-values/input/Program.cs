static class Greeting
{
    public static string /*keep:|*/Hello(string name = "world") => "Hello, " + name;

    public static string /*|*/Greet(string name = "you") => "Hello, " + name;
}

class Program
{
    static void Main()
    {
        if (Greeting.Greet() != "Hello, you" || Greeting.Hello() != "Hello, world")
        {
            throw new System.Exception("wrong greeting");
        }
    }
}

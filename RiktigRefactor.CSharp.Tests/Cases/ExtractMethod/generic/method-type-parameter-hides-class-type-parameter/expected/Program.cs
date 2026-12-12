#pragma warning disable CS0693
class Box<T>
{
    public static string Name<T>()
    {
        return Extracted<T>();
    }

    private static string Extracted<T>() => typeof(T).Name + "!";
}

class Program
{
    static void Main()
    {
        if (Box<int>.Name<string>() != "String!")
        {
            throw new System.Exception("The name should be String!.");
        }
    }
}

class Program
{
    static readonly int Size = 3;

    static System.Action Make(int count)
    {
        var /*|*/size = 1;
        void Write() => System.Console.Write(size);
        return Write;
    }

    static void Main()
    {
        var first = Make(3);
        if (first == Make(3))
        {
            throw new System.Exception("Each delegate has its own variable.");
        }
    }
}

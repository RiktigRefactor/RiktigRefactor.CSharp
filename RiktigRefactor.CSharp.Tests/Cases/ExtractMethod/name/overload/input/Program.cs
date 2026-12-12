class Program
{
    static string Format(long value) => "long " + value;

    static string Text(int value) => "int " + value;

    static string Twice(int value)
    {
        return /*[*/Text(value) + "!"/*]*/ + Format(4);
    }

    static void Main()
    {
        if (Twice(4) != "int 4!long 4")
        {
            throw new System.Exception("The result should be int 4!long 4.");
        }
    }
}

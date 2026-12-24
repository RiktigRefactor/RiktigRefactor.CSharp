class Program
{
    int Size { get => /*[*/field + 1/*]*/; set; }

    static void Main()
    {
        if (new Program { Size = 2 }.Size != 3)
        {
            throw new System.Exception("The result is not what it was.");
        }
    }
}

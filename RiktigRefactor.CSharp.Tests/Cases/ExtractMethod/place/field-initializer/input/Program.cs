class Program
{
    static int _size = /*[*/3 * 4/*]*/;

    static void Main()
    {
        if (_size != 12)
        {
            throw new System.Exception("The size should be 12.");
        }
    }
}

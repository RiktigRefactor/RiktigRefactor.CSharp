class Program
{
    static void Main()
    {
        /*[*/var text = Format.Of(1);/*]*/
        if (text != "int")
        {
            throw new System.Exception("Without DEBUG, the int overload is chosen.");
        }
    }
}

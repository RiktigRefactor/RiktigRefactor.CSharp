class Program
{
    static void Main()
    {
        int? count = null;
        /*[*/count = 5;/*]*/
        if (count.Value != 5)
        {
            throw new System.Exception("The count should be 5.");
        }
    }
}

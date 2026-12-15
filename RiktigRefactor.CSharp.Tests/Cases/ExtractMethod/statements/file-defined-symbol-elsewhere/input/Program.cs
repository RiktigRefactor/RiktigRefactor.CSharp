class Program
{
    static void Main()
    {
        /*[*/var speed = Speed.Value();/*]*/
        if (speed != 2)
        {
            throw new System.Exception("The speed should be 2.");
        }
    }
}

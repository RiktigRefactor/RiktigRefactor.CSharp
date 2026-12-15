class Program
{
    static void Main()
    {
        int speed = Extracted();
        if (speed != 2)
        {
            throw new System.Exception("The speed should be 2.");
        }
    }

    private static int Extracted()
    {
        var speed = Speed.Value();
        return speed;
    }
}

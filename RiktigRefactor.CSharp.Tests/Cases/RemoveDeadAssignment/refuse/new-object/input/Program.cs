class Program
{
    class Tracker
    {
        public static int Created;

        public Tracker()
        {
            Created++;
        }
    }

    static void Main()
    {
        var /*|*/ignored = new Tracker();
        if (Tracker.Created != 1)
        {
            throw new System.Exception("Expected one Tracker.");
        }
    }
}

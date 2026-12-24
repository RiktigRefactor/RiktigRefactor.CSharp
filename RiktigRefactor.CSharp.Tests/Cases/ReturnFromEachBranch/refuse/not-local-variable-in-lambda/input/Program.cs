class Program
{
    static void Main()
    {
        System.Func<int, string> getSize = number =>
        {
            string size;
            if (number > 9)
            {
                size = "big";
            }
            else
            {
                size = "small";
            }

            return /*|*/size;
        };
        if (getSize(3) != "small" || getSize(10) != "big")
        {
            throw new System.Exception("10 is big and 3 is small.");
        }
    }
}

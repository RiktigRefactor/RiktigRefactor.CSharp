class Program
{
    static string Describe(object value) => value.ToString()!;

    static void Main()
    {
        if (Describe(/*[*/1/*]*/) != "1" || Describe(/*(*/1L/*)*/) != "1")
        {
            throw new System.Exception("Describe should give 1.");
        }
    }
}

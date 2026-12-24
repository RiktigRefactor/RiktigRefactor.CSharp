using System.Reflection;

class Program
{
    static void Main()
    {
        var three = 3;
        var field = typeof(Program).GetField("Factor", BindingFlags.NonPublic | BindingFlags.Static);
        if (three * /*[*/2/*]*/ != 6 || field is not null)
        {
            throw new System.Exception("There is no field named Factor.");
        }
    }
}

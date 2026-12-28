using System.Reflection;

class Program
{
    static bool HasField(string name) => typeof(Program).GetField(name, BindingFlags.NonPublic | BindingFlags.Static) is not null;

    static void Main()
    {
        var three = 3;
        if (three * /*[*/2/*]*/ != 6 || HasField("Factor"))
        {
            throw new System.Exception("There is no field named Factor.");
        }
    }
}

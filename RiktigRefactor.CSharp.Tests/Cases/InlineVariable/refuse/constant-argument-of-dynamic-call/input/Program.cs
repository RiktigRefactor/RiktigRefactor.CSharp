using System;

class Picker
{
    public string Pick(byte value) => "byte";

    public string Pick(object value) => "object";
}

class Program
{
    static void Main()
    {
        dynamic picker = new Picker();
        var /*|*/zero = 0;
        string picked = picker.Pick(zero);
        if (picked != "object")
        {
            throw new Exception("picked " + picked);
        }
    }
}

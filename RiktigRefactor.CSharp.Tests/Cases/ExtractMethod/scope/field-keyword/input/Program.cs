class Thermostat
{
    public int Celsius
    {
        get => field;
        set
        {
            /*[*/field = value * 2;/*]*/
        }
    }
}

class Program
{
    static void Main()
    {
        if (new Thermostat { Celsius = 2 }.Celsius != 4)
        {
            throw new System.Exception("The temperature should be 4.");
        }
    }
}

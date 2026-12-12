class Thermostat
{
    int _celsius;

    public int Fahrenheit
    {
        get => this._celsius * 9 / 5 + 32;
        set
        {
            /*[*/var celsius = (value - 32) * 5 / 9;/*]*/
            this._celsius = celsius;
        }
    }
}

class Program
{
    static void Main()
    {
        var thermostat = new Thermostat { Fahrenheit = 212 };
        if (thermostat.Fahrenheit != 212)
        {
            throw new System.Exception("The temperature should be 212.");
        }
    }
}

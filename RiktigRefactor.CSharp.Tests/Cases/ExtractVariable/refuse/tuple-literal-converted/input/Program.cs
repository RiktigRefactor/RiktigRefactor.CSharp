using System;

class Program
{
    static string log = "";

    static Step Log(int number)
    {
        log += number;
        return new Step(number);
    }

    record Step(int Number)
    {
        public static implicit operator long(Step step)
        {
            log += "c" + step.Number;
            return step.Number;
        }
    }

    static void Main()
    {
        (long, long) pair = /*[*/(Log(1), Log(2))/*]*/;
        if (pair.Item2 != 2 || log != "1c12c2")
        {
            throw new Exception("Expected each element to be converted as soon as it is evaluated, but got " + log + ".");
        }
    }
}

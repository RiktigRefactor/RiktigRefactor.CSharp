using System;

class Loud
{
    public static implicit operator Loud(int value)
    {
        Program.Log += "converted ";
        return new Loud();
    }
}

class Program
{
    public static string Log = "";

    static int Side()
    {
        Log += "side ";
        return 1;
    }

    static void Use(Loud /*|*/loud, int number)
    {
        Log += "body";
    }

    static void Main()
    {
        Use(5, Side());
        if (Log != "converted side body")
        {
            throw new Exception(Log);
        }
    }
}

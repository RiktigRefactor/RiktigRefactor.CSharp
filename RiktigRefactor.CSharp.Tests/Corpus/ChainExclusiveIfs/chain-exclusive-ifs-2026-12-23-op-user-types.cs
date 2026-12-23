// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
namespace Fake
{
    class String
    {
        public string S = "";
        public static implicit operator String(string s) => new String { S = s };
        public static bool operator ==(String a, String b) { Console.WriteLine("fake == " + a.S + " " + b.S); return true; }
        public static bool operator !=(String a, String b) => false;
        public override bool Equals(object? o) => true;
        public override int GetHashCode() => 0;
    }
    struct Int32
    {
        public int V;
        public static implicit operator Int32(int v) => new Int32 { V = v };
        public static bool operator ==(Int32 a, Int32 b) { Console.WriteLine("fake == " + a.V + " " + b.V); return a.V <= b.V; }
        public static bool operator !=(Int32 a, Int32 b) => false;
        public override bool Equals(object? o) => true;
        public override int GetHashCode() => 0;
    }
    struct Boolean
    {
        public static implicit operator Boolean(bool v) => new Boolean();
        public static bool operator ==(Boolean a, bool b) { Console.WriteLine("fake b== " + b); return true; }
        public static bool operator !=(Boolean a, bool b) => false;
        public override bool Equals(object? o) => true;
        public override int GetHashCode() => 0;
    }
    class P2
    {
        public static void M1(String v)
        {
            /*@a*/if (v == "a")
            {
                Console.WriteLine("M1 first");
            }
            if (v == "b")
            {
                Console.WriteLine("M1 second");
            }
        }
        public static void M2(Int32 v)
        {
            /*@b*/if (v == 1)
            {
                Console.WriteLine("M2 first");
            }
            if (v == 2)
            {
                Console.WriteLine("M2 second");
            }
        }
        public static void M3(Boolean v)
        {
            /*@c*/if (v == true)
            {
                Console.WriteLine("M3 first");
            }
            if (v == false)
            {
                Console.WriteLine("M3 second");
            }
        }
        public static void M4(Int32? v)
        {
            /*@d*/if (v == 1)
            {
                Console.WriteLine("M4 first");
            }
            if (v == 2)
            {
                Console.WriteLine("M4 second");
            }
        }
    }
}
class P
{
    static void Main()
    {
        Fake.P2.M1("a"); Fake.P2.M2(1); Fake.P2.M3(true); Fake.P2.M4(1);
    }
}

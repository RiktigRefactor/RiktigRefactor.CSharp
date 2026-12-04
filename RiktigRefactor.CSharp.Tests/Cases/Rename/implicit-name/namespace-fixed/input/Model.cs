using System;
using System.Collections.Generic;

namespace Model
{
    public class Bag
    {
    }
}

namespace First
{
    public static class FirstExtensions
    {
        static readonly int[] Values = [1];

        public static ref int GetPinnableReference(this Model.Bag bag) => ref Values[0];
    }
}

namespace /*|*/Second
{
    public static class SecondExtensions
    {
        static readonly int[] Values = [2];

        public static ref int GetPinnableReference(this Model.Bag bag) => ref Values[0];
    }
}

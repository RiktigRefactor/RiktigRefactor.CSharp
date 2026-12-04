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
        public static void Deconstruct(this Model.Bag bag, out int left, out int right) => (left, right) = (1, 1);
    }
}

namespace /*|*/Second
{
    public static class SecondExtensions
    {
        public static void Deconstruct(this Model.Bag bag, out int left, out int right) => (left, right) = (2, 2);
    }
}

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
        public static IEnumerator<int> GetEnumerator(this Model.Bag bag) => new List<int> { 1 }.GetEnumerator();
    }
}

namespace /*|*/Second
{
    public static class SecondExtensions
    {
        public static IEnumerator<int> GetEnumerator(this Model.Bag bag) => new List<int> { 2 }.GetEnumerator();
    }
}

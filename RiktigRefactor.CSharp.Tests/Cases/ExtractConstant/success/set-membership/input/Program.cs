using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static bool IsVowel(char letter) => /*[*/new HashSet<char> { 'a', 'e', 'i', 'o', 'u' }/*]*/.Contains(letter);

    static void Main() => Check(IsVowel('e'), true);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

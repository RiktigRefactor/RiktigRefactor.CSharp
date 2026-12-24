using System;

var one = 1;
var two = 2;
if (Pair(one, Next()) + Pair(two, Next()) != "1 33 4")
{
    throw new Exception("An argument reached the wrong parameter.");
}

int Next() => ++two;
static string /*|*/Pair(int left, int right) => $"{left} {right}";

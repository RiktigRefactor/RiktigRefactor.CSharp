using System;

var one = 1;
var two = 2;
if (Pair(Next(), one) + Pair(left: two, right: Next()) != "1 33 4")
{
    throw new Exception("An argument reached the wrong parameter.");
}

int Next() => ++two;
static string Pair(int right, int left) => $"{left} {right}";

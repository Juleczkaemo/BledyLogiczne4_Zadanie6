using System;
class Program
{
    static void Main() //zadanie poprawne
    {
        string wyrazenie = "{[()]}";
        Stack<char> stos = new Stack<char>();
        bool poprawne = true;

        foreach (char znak in wyrazenie)
        {
            if (znak == '(' || znak == '[' || znak == '{')
            {
                stos.Push(znak);
            }

            else if (znak == ')' || znak == ']' || znak == '}')
            {
                if (stos.Count == 0)
                {
                    poprawne = false;
                    break;
                }
                stos.Pop();
            }
        }
        poprawne = true && (stos.Count == 0);
    }
}
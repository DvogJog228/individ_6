using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;

namespace individ_6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите инфиксное выражение: ");
            string infix = Console.ReadLine();

            string prefix = ConvertToPrefix(infix);
            Console.WriteLine($"Префиксное выражение: {prefix}");

            Console.ReadLine();
        }

        static string ConvertToPrefix(string infix)
        {
            string reversed = new string(infix.Reverse().ToArray());

            string swapped = "";
            foreach (char c in reversed)
            {
                if (c == '(') swapped += ')';
                else if (c == ')') swapped += '(';
                else swapped += c;
            }

            string postfix = InfixToPostfix(swapped);

            string prefix = new string(postfix.Reverse().ToArray());

            return prefix;
        }

        static string InfixToPostfix(string expression)
        {
            string result = "";
            Stack<char> stack = new Stack<char>();

            foreach (char c in expression)
            {
                if (char.IsLetterOrDigit(c))
                {
                    result += c; 
                }
                else if (c == '(')
                {
                    stack.Push(c);
                }
                else if (c == ')')
                {
                    while (stack.Peek() != '(')
                        result += stack.Pop();
                    stack.Pop(); 
                }
                else if (IsOperator(c))
                {
                    while (stack.Count > 0 && stack.Peek() != '(' &&
                    GetPriority(stack.Peek()) >= GetPriority(c))
                    {
                        result += stack.Pop();
                    }
                    stack.Push(c);
                }
            }

           
            while (stack.Count > 0)
                result += stack.Pop();

            return result;
        }

        static bool IsOperator(char c)
        {
            return c == '+' || c == '-' || c == '*' || c == '/';
        }

        static int GetPriority(char op)
        {
            if (op == '*' || op == '/') return 2;
            if (op == '+' || op == '-') return 1;
            return 0;
        }
    }
}
    



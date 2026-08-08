using System;
using System.Collections.Generic;

namespace calculator
{
    public static class Program
    {
        static void Main(string[] args)
        {
            string expression;
            Console.WriteLine("----------------------------");
            Console.WriteLine("Welcome to my calculator");
            Console.WriteLine("----------------------------");
            while (true)
            {
                Console.Write("Enter the Equation: ");
                expression = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(expression))
                {
                    Console.WriteLine("Please enter a valid equation!\n");
                    continue;
                }

                List<string> tokens = Tokenize(expression);
                if (CheckValidation.CheckAll(tokens))
                {
                    try
                    {
                        double result = CheckValidation.Calc(tokens);
                        Console.WriteLine($"Result = {result}\n");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error during evaluation: {ex.Message}\n");
                    }
                }
                else
                {
                    Console.WriteLine("Please correct the equation and try again.\n");
                }
            }
        }

        private static List<string> Tokenize(string expression)
        {
            List<string> tokens = new List<string>();
            string currentToken = "";

            foreach (char c in expression)
            {
                if (char.IsWhiteSpace(c)) continue;

                if (char.IsDigit(c) || c == '.')
                {
                    currentToken += c;
                }
                else if (IsSymbol(c))
                {
                    if (!string.IsNullOrEmpty(currentToken))
                    {
                        tokens.Add(currentToken);
                        currentToken = "";
                    }
                    tokens.Add(c.ToString());
                }
                else
                {
                    if (!string.IsNullOrEmpty(currentToken))
                    {
                        tokens.Add(currentToken);
                        currentToken = "";
                    }
                    tokens.Add(c.ToString());
                }
            }

            if (!string.IsNullOrEmpty(currentToken))
            {
                tokens.Add(currentToken);
            }

            return tokens;
        }

        private static bool IsSymbol(char c)
        {
            return c == '+' || c == '-' || c == '*' || c == '/' || c == '÷' || c == '(' || c == ')';
        }
    }
}
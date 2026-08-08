using System;
using System.Collections.Generic;

namespace calculator
{
    public static class CheckValidation
    {
        public static double Calc(List<string> tokens)
        {
            List<string> postfix = ConvertToPostfix(tokens);
            return EvaluatePostfix(postfix);
        }

        public static bool CheckAll(List<string> tokens)
        {
            if (tokens == null || tokens.Count == 0) return false;

            int balance = 0;
            int count = tokens.Count;

            if ((IsOperator(tokens[0]) && tokens[0] != "-") || IsOperator(tokens[count - 1]))
            {
                Console.WriteLine("Invalid operation at start or end of equation!");
                return false;
            }

            for (int i = 0; i < count; i++)
            {
                string curr = tokens[i];

                if (!IsOperator(curr) && curr != "(" && curr != ")" && !double.TryParse(curr, out _))
                {
                    Console.WriteLine($"Error: '{curr}' is not valid!");
                    return false;
                }

                if (curr == "(") balance++;
                else if (curr == ")") balance--;

                if (balance < 0)
                {
                    Console.WriteLine("The brackets are not balanced!");
                    return false;
                }

                if (i < count - 1)
                {
                    string next = tokens[i + 1];

                    if (IsOperator(curr) && IsOperator(next))
                    {
                        Console.WriteLine("You can't have consecutive operators!");
                        return false;
                    }

                    if ((curr == "/" || curr == "÷") && next == "0")
                    {
                        Console.WriteLine("You can't divide by zero!");
                        return false;
                    }
                }
            }

            if (balance != 0)
            {
                Console.WriteLine("The brackets are not balanced!");
                return false;
            }

            return true;
        }

        private static List<string> ConvertToPostfix(List<string> tokens)
        {
            List<string> output = new List<string>();
            Stack<string> operators = new Stack<string>();

            foreach (var token in tokens)
            {
                if (double.TryParse(token, out _))
                {
                    output.Add(token);
                }
                else if (token == "(")
                {
                    operators.Push(token);
                }
                else if (token == ")")
                {
                    while (operators.Count > 0 && operators.Peek() != "(")
                    {
                        output.Add(operators.Pop());
                    }
                    if (operators.Count > 0) operators.Pop();
                }
                else if (IsOperator(token))
                {
                    while (operators.Count > 0 && GetPrecedence(operators.Peek()) >= GetPrecedence(token))
                    {
                        output.Add(operators.Pop());
                    }
                    operators.Push(token);
                }
            }

            while (operators.Count > 0)
            {
                output.Add(operators.Pop());
            }

            return output;
        }

        private static double EvaluatePostfix(List<string> postfix)
        {
            Stack<double> stack = new Stack<double>();

            foreach (var token in postfix)
            {
                if (double.TryParse(token, out double number))
                {
                    stack.Push(number);
                }
                else if (IsOperator(token))
                {
                    if (stack.Count < 2) throw new InvalidOperationException("It's not a valid equation!");

                    double b = stack.Pop();
                    double a = stack.Pop();

                    switch (token)
                    {
                        case "+": stack.Push(a + b); break;
                        case "-": stack.Push(a - b); break;
                        case "*": stack.Push(a * b); break;
                        case "/":
                        case "÷":
                            if (b == 0) throw new DivideByZeroException("You can't divide by zero!");
                            stack.Push(a / b);
                            break;
                    }
                }
            }

            return stack.Count > 0 ? stack.Pop() : 0;
        }

        private static bool IsOperator(string token) =>
            token == "+" || token == "-" || token == "*" || token == "/" || token == "÷";

        private static int GetPrecedence(string op) =>
            (op == "*" || op == "/" || op == "÷") ? 2 : (op == "+" || op == "-") ? 1 : 0;
    }
}
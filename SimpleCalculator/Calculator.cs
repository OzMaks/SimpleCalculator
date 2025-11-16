using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleCalculator
{
    public static class Calculator
    {
        private static void PrintInstruction()
        {

            string message = 
                """
                === CONSOLE CALCULATOR ===
                Supported operations: +  -  *  /  ( )
                Example: 3 + 4 * (7 + 9)
                Unary minus supported: -5 + 3
                Decimal separator: dot '.', comma ',' is not allowed.
                """;
            Console.WriteLine(message);
        }

        public static void Start()
        {
            PrintInstruction();
            while (true)
            {
                Console.WriteLine("\n=== Menu ===");
                Console.WriteLine("1 - Enter expression");
                Console.WriteLine("2 - Exit");
                Console.Write("Your choice: ");

                string choice = Console.ReadLine().Trim();

                if (choice == "2")
                {
                    Console.WriteLine("The work is complete.");
                    break;
                }
                else if (choice == "1")
                {
                    Console.Write("Enter expression: ");
                    string input = Console.ReadLine().Trim();

                    if (input == null || string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("Error: empty input.");
                        continue;
                    }

                    try
                    {
                        ValidateParentheses(input);

                        var tokenizer = new Tokenizer(input);
                        var parser = new ExpressionConvertor(tokenizer);
                        double result = parser.ParseExpression();

                        if (parser.CurrentToken.Type != TokenType.EOF)
                            throw new Exception("Unexpected characters after the end of expression.");

                        Console.WriteLine($"Result: {result}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
                else
                {
                    Console.WriteLine("Error: Invalid selection. Please enter '1' or '2'.");
                }
            }
        }

        private static void ValidateParentheses(string input)
        {
            int lparen = 0;
            int rparen = 0;

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];

                if (c == '(')
                {
                    lparen++;
                }
                else if (c == ')')
                {
                    rparen++;
                }
            }

            if (lparen > rparen)
                throw new Exception("Missing ')' or Unexpected'('");
            if (lparen < rparen)
                throw new Exception("Missing '(' or Unexpected')'.");
        }
    }
}  



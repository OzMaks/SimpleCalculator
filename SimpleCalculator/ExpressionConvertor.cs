using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleCalculator
{
    internal class ExpressionConvertor
    {
        private readonly Tokenizer _tokenizer;
        private Token _currentToken;

        public Token CurrentToken => _currentToken;

        public ExpressionConvertor(Tokenizer tokenizer)
        {
            _tokenizer = tokenizer;
            _currentToken = _tokenizer.GetNextToken();
        }

        private void Eat(TokenType type)
        {
            if (_currentToken.Type == type)
            {
                _currentToken = _tokenizer.GetNextToken();
            }
            else
            {
                throw new Exception($"Expected '{type}', received '{_currentToken.Type}'");
            }
        }

        public double ParseExpression()
        {
            double result = ParseTerm();

            while (_currentToken.Type == TokenType.Plus || _currentToken.Type == TokenType.Minus)
            {
                if (_currentToken.Type == TokenType.Plus)
                {
                    Eat(TokenType.Plus);
                    result += ParseTerm();
                }
                else
                {
                    Eat(TokenType.Minus);
                    result -= ParseTerm();
                }
            }

            return result;
        }

        private double ParseTerm()
        {
            double result = ParseFactor();

            while (_currentToken.Type == TokenType.Multiply || _currentToken.Type == TokenType.Divide)
            {
                if (_currentToken.Type == TokenType.Multiply)
                {
                    Eat(TokenType.Multiply);
                    result *= ParseFactor();
                }
                else
                {
                    Eat(TokenType.Divide);
                    double divisor = ParseFactor();
                    if (divisor == 0)
                        throw new Exception("Division by zero.");
                    result /= divisor;
                }
            }

            return result;
        }

        private double ParseFactor()
        {
            if (_currentToken.Type == TokenType.Minus)
            {
                Eat(TokenType.Minus);
                return -ParseFactor();
            }

            if (_currentToken.Type == TokenType.Number)
            {
                string val = _currentToken.Value;
                Eat(TokenType.Number);

                if (!double.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out double num))
                    throw new Exception($"Invalid number: {val}");

                return num;
            }

            if (_currentToken.Type == TokenType.LParen)
            {
                Eat(TokenType.LParen);
                double result = ParseExpression();
                Eat(TokenType.RParen);
                return result;
            }

            throw new Exception("Unexpected token.");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleCalculator
{
    public class Tokenizer
    {
        private readonly string _text;
        private int _pos;

        public Tokenizer(string text)
        {
            _text = text.Replace(" ", "");
        }

        public Token GetNextToken()
        {
            if (_pos >= _text.Length)
                return new Token(TokenType.EOF);

            char current = _text[_pos];

            if (char.IsDigit(current) || current == '.')
            {
                return NumberToken();
            }

            _pos++;

            return current switch
            {
                '+' => new Token(TokenType.Plus),
                '-' => new Token(TokenType.Minus),
                '*' => new Token(TokenType.Multiply),
                '/' => new Token(TokenType.Divide),
                '(' => new Token(TokenType.LParen),
                ')' => new Token(TokenType.RParen),
                _ => throw new Exception($"Unknown symbol '{current}'")
            };
        }

        private Token NumberToken()
        {
            int start = _pos;
            bool hasDot = false;

            while (_pos < _text.Length &&
                   (char.IsDigit(_text[_pos]) || _text[_pos] == '.' || _text[_pos] == ','))
            {
                if (_text[_pos] == ',')
                {
                    throw new Exception("Incorrect number format.");
                }

                if (_text[_pos] == '.')
                {
                    if (hasDot)
                        throw new Exception("Incorrect number format.");
                    hasDot = true;
                }
                _pos++;
            }

            string num = _text.Substring(start, _pos - start);
            return new Token(TokenType.Number, num);
        }
    }
}

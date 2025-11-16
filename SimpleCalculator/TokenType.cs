using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleCalculator
{
    public enum TokenType
    {
        Number,     // число
        Plus,       // +
        Minus,      // -
        Multiply,   // *
        Divide,     // /
        LParen,     // (
        RParen,     // )
        EOF         // кінець виразу
    }
}

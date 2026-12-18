namespace Lox
{
    public class Token(TokenType type, string lexeme, object literal, int line)
    {
        public readonly TokenType type = type;
        public readonly string lexeme = lexeme;
        public readonly object literal = literal;
        public readonly int line = line;

        public string LoxToString()
        {
            return type + " " + lexeme + " " + literal;
        }
    }
}

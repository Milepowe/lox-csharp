namespace Lox
{
    public static class Lox
    {
        static bool hadError = false;
        static bool hadRuntimeError = false;

        public static int RunFile(string path)
        {
            StreamReader sr = new(path);

            Run(sr.ReadToEnd());

            if (hadError)
                return 65;
            if (hadRuntimeError)
                return 70;

            return 0;
        }

        public static void RunPrompt()
        {
            while (true)
            {
                Console.Write("> ");
                Run(Console.ReadLine());
                hadError = false;
            }
        }

        private static void Run(string source)
        {
            Scanner scanner = new(source);
            List<Token> tokens = scanner.ScanTokens();

            foreach (Token token in tokens)
            {
                Console.WriteLine(token.LoxToString());
            }
        }

        static void Main(string[] args)
        {
            if (args.Length > 1)
            {
                Console.WriteLine("Usage: lox [script]");
                Environment.Exit(64);
            }
            else if (args.Length == 1)
            {
                Environment.Exit(RunFile(args[0]));
            }
            else
            {
                RunPrompt();
            }
        }

        public static void Error(int line, string message)
        {
            Report(line, "", message);
        }

        public static void Error(Token token, string message)
        {
            if (token.type == TokenType.EOF)
            {
                Report(token.line, " at end", message);
            }
            else
            {
                Report(token.line, " at '" + token.lexeme + "'", message);
            }
        }

        private static void Report(int line, string where, string message)
        {
            Console.Error.WriteLine(
                "[line " + line.ToString() + "] Error" + where + ": " + message
            );
            hadError = true;
        }

        public static void Exit(int code)
        {
            Environment.Exit(code);
        }
    }
}

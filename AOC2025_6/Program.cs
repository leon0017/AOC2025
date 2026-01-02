namespace AOC2025_6;

class Program
{
    static void Main(string[] args)
    {
        string[] input = File.ReadAllLines("/home/leon/AOC2025_6/input.txt");
        List<Expression> expressions = GetExpressions(input);
        long sum = 0;
        foreach (var expression in expressions)
        {
            System.Console.WriteLine($"{expression}: {expression.Calculate()}");
            sum += expression.Calculate();
        }
        System.Console.WriteLine(sum);
    }

    static List<Expression> GetExpressions(string[] input)
    {
        List<Expression> expressions = [];
        int operationLineIndex = input.Length - 1;
        string operationLine = input[operationLineIndex];
        for (int i = 0; i < operationLine.Length; i++)
        {
            char c = operationLine[i];
            Operation? cOperation = GetOperation(c);

            if (cOperation == null) continue;
            Expression expression = new()
            {
                values = [],
                operation = (Operation)cOperation,
            };

            int? cIndexBeforeNextOperation = null; // null if end of operation line
            for (int j = i + 1; j < operationLine.Length; j++)
            {
                if (GetOperation(operationLine[j]) != null)
                {
                    cIndexBeforeNextOperation = j - 1;
                    break;
                }
            }

            int lastDigitIndex = cIndexBeforeNextOperation ?? operationLine.Length - 1;
            
            //Part1AddValues(expression, input, i, lastDigitIndex, operationLineIndex);
            Part2AddValues(expression, input, i, lastDigitIndex, operationLineIndex);

            expressions.Add(expression);
        }
        return expressions;
    }

    static void Part1AddValues(Expression expression, string[] input, int i, int lastDigitIndex, int operationLineIndex)
    {
        for (int j = 0; j < input.Length; j++)
        {
            if (j != operationLineIndex)
            {
                expression.values.Add(long.Parse(input[j][i..(lastDigitIndex + 1)].Replace(" ", "")));
            }
        }
    }

    static long Part2AddValues(Expression expression, string[] input, int i, int lastDigitIndex, int operationLineIndex)
    {
        // i is the starting digit index
        // lastDigitIndex is the ending digit index
        for (int digitI = lastDigitIndex; digitI >= i; digitI--) // Go from right<--left
        {
            string valueRaw = "";
            for (int lineI = 0; lineI < input.Length; lineI++)
            {
                if (lineI != operationLineIndex)
                {
                    char c = input[lineI][digitI];
                    System.Console.WriteLine(c);
                    if (c != ' ')
                        valueRaw += c;
                }
            }
            if (valueRaw != "")
                expression.values.Add(long.Parse(valueRaw));
        }
        return 0;
    }

    static Operation? GetOperation(char c)
    {
        return c switch
        {
            '+' => Operation.Add,
            '*' => Operation.Multiply,
            ' ' => null,
            _ => throw new Exception($"Operation character '{c}' does not have GetOperation implementation"),
        };
    }

    static long ApplyOperation(Operation operation, long result, long a)
    {
        return operation switch
        {
            Operation.Add => result + a,
            Operation.Multiply => (result == 0 ? result + 1 : result) * a,
            _ => throw new Exception($"Operation {operation} does not have ApplyOperation implementation")
        };
    }

    struct Expression
    {
        public List<long> values;
        public Operation operation;

        public readonly long Calculate()
        {
            long result = 0;
            for (int i = 0; i < values.Count; i++) result = ApplyOperation(operation, result, values[i]);
            return result;
        }

        public override readonly string ToString()
        {
            return string.Join(" " + (char) operation + " ", values);
        }
    }

    enum Operation : byte
    {
        Add = (byte)'+',
        Multiply = (byte)'*'
    }
}

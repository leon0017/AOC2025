namespace AOC2025_3;

class Program
{
    static void Main(string[] args)
    {
        string[] input = File.ReadAllLines("/home/leon/AOC2025_3/input.txt");
        long totalJoltage = 0;
        // foreach (string bank in input)
        // {
        //     List<int> largestCombinations = [];
        //     for (int i = 0; i < bank.Length; i++)
        //     {
        //         char firstDigitC = bank[i];
        //         List<int> innerLargestCombinations = [];
        //         for (int j = i + 1; j < bank.Length; j++)
        //         {
        //             char secondDigitC = bank[j];
        //             int combination = int.Parse($"{firstDigitC}{secondDigitC}");
        //             innerLargestCombinations.Add(combination);
        //         }
        //         largestCombinations.Add(LargestCombination(innerLargestCombinations));
        //     }
        //     totalJoltage += LargestCombination(largestCombinations);
        // }

        foreach (string bank in input)
        {
            totalJoltage += long.Parse(HandleBank(bank));   
        }

        System.Console.WriteLine(totalJoltage);
    }

    static string HandleBank(string bank)
    {
        string best12 = "";
        int digitsRemaining = 12;

        int previousBestIndex = 0;

        while (digitsRemaining > 0)
        {
            List<JoltageValueIndex> valueIndexes = [];
            for (int i = previousBestIndex; i < bank.Length; i++)
            {
                int digit = int.Parse(""+bank[i]);
                valueIndexes.Add(new()
                {
                    digit = digit,
                    index = i
                });
            }

            JoltageValueIndex biggestAllowedValueIndex = new()
            {
                digit = -1,
                index = -1
            };
            foreach (JoltageValueIndex valueIndex in valueIndexes)
            {
                int digitsRemainingAfterI = bank.Length - valueIndex.index - 1;
                // System.Console.WriteLine(valueIndex);
                if (valueIndex.digit > biggestAllowedValueIndex.digit && digitsRemainingAfterI >= digitsRemaining - 1)
                {
                    biggestAllowedValueIndex = valueIndex;
                    // System.Console.WriteLine("  " + biggestAllowedValueIndex);
                }
            }
            // System.Console.WriteLine("----");
            
            best12 += ""+biggestAllowedValueIndex.digit;
            previousBestIndex = biggestAllowedValueIndex.index + 1;
            digitsRemaining--;
        }

        return best12;
    }

    struct JoltageValueIndex
    {
        public int digit;
        public int index;

        public override readonly string ToString()
        {
            return $"{index}: {digit}";
        }
    }

    static int LargestCombination(List<int> combinations)
    {
        if (combinations.Count == 0)
            return 0;
        int currentLargest = combinations[0];
        for (int i = 1; i < combinations.Count; i++)
        {
            if (combinations[i] > currentLargest)
            {
                currentLargest = combinations[i];
            }
        }
        return currentLargest;
    }
}

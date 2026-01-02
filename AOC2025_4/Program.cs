namespace AOC2025_4;

class Program
{
    static void Main(string[] args)
    {
        string[] input = File.ReadAllLines("/home/leon/AOC2025_4/input.txt");

        // Create grid 2d array
        PaperType[][] grid = new PaperType[input.Length][];
        for (int i = 0; i < grid.Length; i++) grid[i] = new PaperType[input[i].Length];

        for (int i = 0; i < grid.Length; i++)
        {
            PaperType[] innerGrid = grid[i];
            for (int j = 0; j < innerGrid.Length; j++)
            {
                grid[i][j] = GetPaperType(input[i][j]);
            }
        }

        // Part 1:
        int accessiblePaperCount = 0;
        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (grid[i][j] != PaperType.Empty)
                {
                    int adjacentPaperCount = AdjacentPaperCount(grid, i, j, grid.Length, grid[i].Length);
                    if (adjacentPaperCount < 4)
                    {
                        grid[i][j] = PaperType.AccessiblePaper;
                        accessiblePaperCount++;
                    }
                }
            }
        }

        System.Console.WriteLine(accessiblePaperCount);

        // Part 2:
        int totalRemoveCount = 0;
        int prevRemoveCount;
        do
        {
            prevRemoveCount = SetAndRemoveAccessiblePaper(grid);
            totalRemoveCount += prevRemoveCount;
        } while (prevRemoveCount > 0);

        System.Console.WriteLine(totalRemoveCount);
    }

    static int SetAndRemoveAccessiblePaper(PaperType[][] grid)
    {
        int removeCount = 0;
        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (grid[i][j] != PaperType.Empty)
                {
                    int adjacentPaperCount = AdjacentPaperCount(grid, i, j, grid.Length, grid[i].Length);
                    if (adjacentPaperCount < 4)
                    {
                        grid[i][j] = PaperType.Empty;
                        removeCount++;
                    }
                }
            }
        }
        return removeCount;
    }

    static int AdjacentPaperCount(PaperType[][] grid, int i, int j, int lenI, int lenJ)
    {
        List<(int, int)> adjacentIndices = [];
        // Surrounding 8
        adjacentIndices.Add((i - 1, j - 1));    // Top Left
        adjacentIndices.Add((i - 1, j));        // Top Middle
        adjacentIndices.Add((i - 1, j + 1));    // Top Right
        adjacentIndices.Add((i, j - 1));        // Left
        adjacentIndices.Add((i, j + 1));        // Right
        adjacentIndices.Add((i + 1, j - 1));    // Bottom Left
        adjacentIndices.Add((i + 1, j));        // Bottom Middle
        adjacentIndices.Add((i + 1, j + 1));    // Bottom Right
        
        // Remove invalid bounds
        List<(int, int)> validAdjacentIndices = [];
        foreach (var adjacentPos in adjacentIndices)
        {
            var adjI = adjacentPos.Item1;
            var adjJ = adjacentPos.Item2;
            if (adjI >= 0 && adjJ >= 0 && adjI < lenI && adjJ < lenJ)
                validAdjacentIndices.Add(adjacentPos);
        }

        // Count paper
        int adjacentPaperCount = 0;
        foreach (var adjacentPos in validAdjacentIndices)
        {
            var adjI = adjacentPos.Item1;
            var adjJ = adjacentPos.Item2;
            if (grid[adjI][adjJ] != PaperType.Empty)
                adjacentPaperCount++;
        }

        return adjacentPaperCount;
    }

    static PaperType GetPaperType(char c)
    {
        return c == '@' ? PaperType.Paper : PaperType.Empty;
    }

    enum PaperType : byte
    {
        Empty = (byte)'.',
        Paper = (byte)'@',
        AccessiblePaper = (byte)'x'
    }
}

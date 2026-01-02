using System.Numerics;

namespace AOC2025_7;

class Program
{
    static void Main(string[] args)
    {
        string[] input = File.ReadAllLines("/home/leon/AOC2025_7/input_example.txt");
        ObjectType[][] grid = CreateGrid(input);
        
        // int y = 0;
        // int beamSplitCount = 0;
        // while (y != grid.Length - 1)
        // {
        //     ObjectType[] gridLine = grid[y];
        //     for (int x = 0; x < gridLine.Length; x++)
        //     {
        //         ObjectType objectType = gridLine[x];
        //         ObjectType objectTypeBelow = grid[y+1][x];
        //         ObjectType? objectTypeLeftBelow = x - 1 < 0 ? null : grid[y+1][x-1];
        //         ObjectType? objectTypeRightBelow = x + 1 >= gridLine.Length ? null : grid[y+1][x+1];
        //         if (objectType == ObjectType.Start || objectType == ObjectType.Beam)
        //         {
        //             if (objectTypeBelow == ObjectType.Empty)
        //             {
        //                 objectTypeBelow = ObjectType.Beam;
        //             }
        //             else if (objectTypeBelow == ObjectType.Splitter)
        //             {
        //                 if (objectTypeLeftBelow != null)
        //                 {
        //                     objectTypeLeftBelow = ObjectType.Beam;
        //                 }
        //                 if (objectTypeRightBelow != null)
        //                 {
        //                     objectTypeRightBelow = ObjectType.Beam;
        //                 }
        //                 beamSplitCount++;
        //             }
        //         }
        //         char[] belowCharArr = input[y+1].ToCharArray();
        //         grid[y+1][x] = objectTypeBelow;
        //         belowCharArr[x] = (char)objectTypeBelow;
        //         if (objectTypeLeftBelow != null) {
        //             grid[y+1][x-1] = (ObjectType)objectTypeLeftBelow;
        //             belowCharArr[x-1] = (char)(ObjectType)objectTypeLeftBelow;
        //         }
        //         if (objectTypeRightBelow != null) {
        //             grid[y+1][x+1] = (ObjectType)objectTypeRightBelow;
        //             belowCharArr[x+1] = (char)(ObjectType)objectTypeRightBelow;
        //         }
        //         input[y+1] = new string(belowCharArr);
        //     }

        //     y++;
        // }

        // System.Console.WriteLine(string.Join("\n", input));
        // System.Console.WriteLine("Beam split a total of " + beamSplitCount + " times.");

        int[][] beamPossibilityGrid = new int[input.Length][];
        for (int i = 0; i < grid.Length; i++) beamPossibilityGrid[i] = new int[input[i].Length];
        int y = 0;
        while (y != grid.Length - 1)
        {
            ObjectType[] gridLine = grid[y];
            for (int x = 0; x < gridLine.Length; x++)
            {
                SimulatePossibility(beamPossibilityGrid, x, y, grid);
            }

            y++;
        }
        int beamPossibilitySum = 0;
        for (int i = 0; i < beamPossibilityGrid[beamPossibilityGrid.Length - 1].Length; i++)
            beamPossibilitySum += beamPossibilityGrid[beamPossibilityGrid.Length - 1][i];
        System.Console.WriteLine(beamPossibilitySum);

        //System.Console.WriteLine(BigInteger.Pow(2, beamSplitCount));
    }

    static void SimulatePossibility(int[][] beamPossibilityGrid, int x, int y, ObjectType[][] grid)
    {
        ObjectType[] gridLine = grid[y];
        ObjectType objectType = gridLine[x];
        ObjectType objectTypeBelow = grid[y+1][x];
        ObjectType? objectTypeLeftBelow = x - 1 < 0 ? null : grid[y+1][x-1];
        ObjectType? objectTypeRightBelow = x + 1 >= gridLine.Length ? null : grid[y+1][x+1];
        if (objectType == ObjectType.Start || objectType == ObjectType.Beam)
        {
                if (objectType == ObjectType.Start || objectType == ObjectType.Beam)
                {
                    if (objectType == ObjectType.Start)
                    {
                        beamPossibilityGrid[y][x] = 1; // TODO: does this affect?
                    }
                    if (objectTypeBelow == ObjectType.Empty)
                    {
                        objectTypeBelow = ObjectType.Beam;
                        beamPossibilityGrid[y+1][x] = beamPossibilityGrid[y][x]+1;
                    }
                    else if (objectTypeBelow == ObjectType.Splitter)
                    {
                        if (objectTypeLeftBelow != null)
                        {
                            objectTypeLeftBelow = ObjectType.Beam;
                            beamPossibilityGrid[y+1][x-1] = beamPossibilityGrid[y+1][x-1] + beamPossibilityGrid[y][x]+1;
                        }
                        if (objectTypeRightBelow != null)
                        {
                            objectTypeRightBelow = ObjectType.Beam;
                            beamPossibilityGrid[y+1][x+1] = beamPossibilityGrid[y+1][x+1] + beamPossibilityGrid[y][x]+1;
                        }
                        //beamSplitCount++;
                    }
                }
                grid[y+1][x] = objectTypeBelow;
                if (objectTypeLeftBelow != null)
                    grid[y+1][x-1] = (ObjectType)objectTypeLeftBelow;
                if (objectTypeRightBelow != null)
                    grid[y+1][x+1] = (ObjectType)objectTypeRightBelow;
        }
    }

    static ObjectType[][] CreateGrid(string[] input)
    {
        // Initialize empty grid
        ObjectType[][] grid = new ObjectType[input.Length][];
        for (int i = 0; i < grid.Length; i++) grid[i] = new ObjectType[input[i].Length];

        // Fill grid
        for (int i = 0; i < input.Length; i++)
        {
            string gridLineRaw = input[i];
            for (int j = 0; j < gridLineRaw.Length; j++)
            {
                grid[i][j] = (ObjectType)gridLineRaw[j];
            }
        }

        return grid;
    }

    enum ObjectType : byte
    {
        Empty = (byte)'.',
        Start = (byte)'S',
        Splitter = (byte)'^',
        Beam = (byte)'|'
    }
}

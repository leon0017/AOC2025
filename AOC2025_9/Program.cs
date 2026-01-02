namespace AOC2025_9;

class Program
{

    static void Main(string[] args)
    {
        string[] input = File.ReadAllLines("/home/leon/AOC2025_9/input.txt");
        List<Pos2D> positions = [];
        foreach (var line in input)
        {
            var split = line.Split(",");
            positions.Add(new()
            {
                x = long.Parse(split[0]),
                y = long.Parse(split[1])
            });
        }

        long currentLargestArea = 0;
        positions.ForEach(pos1 =>
        {
            positions.ForEach(pos2 =>
            {
                long area = Area(pos1, pos2);
                //System.Console.WriteLine(pos1 + " & " + pos2 + ": " + area);
                if (area > currentLargestArea)
                {
                    currentLargestArea = area;
                }
            });
        });
        System.Console.WriteLine(currentLargestArea);

        
    }

    static long Area(Pos2D a, Pos2D b)
    {
        long w = Math.Abs(a.x - b.x) + 1;
        long l = Math.Abs(a.y - b.y) + 1;
        return w * l;
    }

    struct Pos2D
    {
        public long x;
        public long y;

        public override readonly string ToString()
        {
            return $"{x},{y}";
        }

        public readonly double Distance(Pos2D pos)
        {
            return Math.Sqrt(Math.Pow(x - pos.x, 2) + Math.Pow(y - pos.y, 2));
        }
    }
}

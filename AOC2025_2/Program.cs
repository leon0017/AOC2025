using System.ComponentModel;

namespace AOC2025_2;

class Program
{
    static void Main(string[] args)
    {
        var input = File.ReadAllText("/home/leon/AOC2025_2/input.txt");
        var rangesRaw = input.Split(",");
        List<Range> ranges = [];
        foreach (var rangeRaw in rangesRaw)
        {
            var rangeSplit = rangeRaw.Split("-");
            ranges.Add(new Range()
                {
                    lower = long.Parse(rangeSplit[0]),
                    higher = long.Parse(rangeSplit[1])
                }
            );
        }

        long invalidIDSum = 0;

        foreach (var range in ranges)
        {
            for (long id = range.lower; id <= range.higher; id++)
            {
                if (IsInvalidAnyRepeatMethodID(id))
                {
                    invalidIDSum += id;
                }
            }
        }

        System.Console.WriteLine(invalidIDSum);
    }

    static bool IsInvalidHalfMethodID(long id)
    {
        string s = ""+id;

        if (s.Length % 2 == 1)
            return false; // Must be valid if odd length

        string first = s[0..(s.Length / 2)];
        string last = s[(s.Length / 2)..s.Length];

        return first == last;
    }

    static bool IsInvalidAnyRepeatMethodID(long id)
    {
        string s = ""+id;

        int sectionLen = s.Length / 2;
        bool invalid = false;

        // System.Console.WriteLine(id + ":");

        while (!invalid && sectionLen > 0)
        {
            // System.Console.WriteLine("  " + id + ": " + sectionLen);
            string[] sections = new string[(s.Length / sectionLen) + (s.Length % sectionLen)];
            for (int i = 0; i < s.Length; i += sectionLen)
            {
                var section = s.Substring(i, Math.Min(sectionLen, s.Length - i));
                sections[i / sectionLen] = section;
            }

            // Source - https://stackoverflow.com/a
            // Posted by Tim Schmelter, modified by community. See post 'Timeline' for change history
            // Retrieved 2025-12-04, License - CC BY-SA 3.0
            string firstItem = sections[0];
            bool allEqual = sections.Skip(1)
                .All(s => string.Equals(firstItem, s, StringComparison.InvariantCultureIgnoreCase));
            invalid = allEqual;

            // System.Console.WriteLine("    " + string.Join(", ", sections));

            sectionLen--;
        }

        // System.Console.WriteLine("  " + (invalid ? "IN" : "") + "VALID");
        if (invalid)
            System.Console.WriteLine(id + " INVALID");

        return invalid;
    }

    public struct Range
    {
        public long lower;
        public long higher;
    }
}

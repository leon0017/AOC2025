namespace AOC2025_5;

class Program
{
    static void Main(string[] args)
    {
        string[] input = File.ReadAllLines("/home/leon/AOC2025_5/input.txt");
        List<string> freshIDRangesRaw = [];
        List<string> availableIDsRaw = [];

        bool encounteredEmptyNewLine = false;
        foreach (string line in input)
        {
            if (line == "")
            {
                encounteredEmptyNewLine = true;
                continue;
            }

            (encounteredEmptyNewLine ? availableIDsRaw : freshIDRangesRaw).Add(line);
        }

        List<ProductIDRange> freshIDRanges = [.. freshIDRangesRaw.Select(rangeRaw => new ProductIDRange()
        {
            min = long.Parse(rangeRaw.Split("-")[0]),
            max = long.Parse(rangeRaw.Split("-")[1])
        })];
        List<long> availableIDs = [.. availableIDsRaw.Select(long.Parse)];

        long freshTotalCount = 0;
        foreach (long availableID in availableIDs)
        {
            bool spoiled = true;
            foreach (ProductIDRange freshIDRange in freshIDRanges)
            {
                if (freshIDRange.InRange(availableID))
                {
                    spoiled = false;
                    break;
                }
            }
            if (!spoiled)
                freshTotalCount++;
        }

        // Part 1 answer
        System.Console.WriteLine("Part 1: " + freshTotalCount);


        long freshTotalEveryRangeCount = 0;
        for (int i = 0; i < freshIDRanges.Count; i++)
        {
            ProductIDRange freshIDRange = freshIDRanges[i];
            if (IsBenign(freshIDRange))
                continue;
            // Go through every other product ID range to check and fix overlaps for the current freshIDRange
            int j = i + 1;
            while (j != i) // Go round until i is reached again
            {
                if (j >= freshIDRanges.Count)
                {
                    j = 0;
                    if (j == i)
                        break;
                }
                ProductIDRange innerFreshIDRange = freshIDRanges[j];
                
                if (!IsBenign(innerFreshIDRange))
                {
                    bool rangeOverlap = RangeOverlap(freshIDRange, innerFreshIDRange);
                    if (rangeOverlap)
                    {
                        var newOverlaps = TreatOverlap(freshIDRange, innerFreshIDRange);
                        freshIDRange = newOverlaps.Item1;
                        innerFreshIDRange = newOverlaps.Item2;
                        freshIDRanges[i] = freshIDRange;
                        freshIDRanges[j] = innerFreshIDRange;
                    }
                }

                j++;
            }
        }

        foreach (ProductIDRange freshIDRange in freshIDRanges)
        {
            if (!IsBenign(freshIDRange))
            {
                freshTotalEveryRangeCount += freshIDRange.max - freshIDRange.min + 1;
            }
        }
        System.Console.WriteLine("Part 2: " + freshTotalEveryRangeCount);
    }
    // Overlap types:
    // 'range' refers to 1st range
    // 'against' refers to 2nd range
    // LOWER MIN, HIGHER MAX
    // In Range:
        // 12-16
        // 13-15
    // Out Range:
        // IMPOSSIBLE
    // Treatment:
        // Get rid of 'against' as 'range' covers everything in the 'against' range

    // LOWER MIN, LOWER MAX
    // In Range:
        // 12-16
        // 13-17
        // (13 - 12) > (16 - 12)
        //     1     >    4: false, which means in range, meaning overlapping
    // Out Range:
        // 12-16
        // 17-18
        // (17 - 12) > (16 - 12)
        //    5      >    4: true, which means out of range, meaning not overlapping
    // Treatment:
        // Get rid of 'against' and bring 'range' maximum up to 'against' maximum

    // HIGHER MIN, HIGHER MAX
    // In Range:
        // 12-16
        // 11-15
        // (15 - 12) < 0
        //     3     < 0: false, which means in range, meaning overlapping
    // Out Range:
        // 12-16
        // 10-11
        // (11 - 12) < 0
        //    -1     < 0: true, which means out of range, meaning not overlapping
    // Treatment:
        // Get rid of 'against' and bring 'range' minimum down to 'against' minimum

    // HIGHER MIN, LOWER MAX
    // In Range:
        // 12-16
        // 11-17
    // Out Range:
        // IMPOSSIBLE
    // Treatment:
        // Get rid of 'against' and set 'range' values to the same as 'against'

    struct ProductIDRange
    {
        public long min;
        public long max;

        public readonly bool InRange(long id)
        {
            return id >= min && id <= max;
        }


        public override readonly string ToString()
        {
            return min + "-" + max;
        }
    }

    enum OverlapType
    {
        LowerMinHigherMax,
        LowerMinLowerMax,
        HigherMinHigherMax,
        HigherMinLowerMax
    }

    static OverlapType GetOverlapType(ProductIDRange range, ProductIDRange against)
    {
        bool lowerMin = range.min <= against.min;
        bool lowerMax = range.max <= against.max;
        bool higherMin = range.min >= against.min;
        bool higherMax = range.max >= against.max;

        if (lowerMin && lowerMax)
            return OverlapType.LowerMinLowerMax;
        else if (higherMin && higherMax)
            return OverlapType.HigherMinHigherMax;
        else if (lowerMin && higherMax)
            return OverlapType.LowerMinHigherMax;
        else if (higherMin && lowerMax)
            return OverlapType.HigherMinLowerMax;
        else
            throw new Exception("Unknown overlap type");
    }

    static bool RangeOverlap(ProductIDRange range, ProductIDRange against)
    {
        OverlapType overlapType = GetOverlapType(range, against);
        if (overlapType == OverlapType.LowerMinHigherMax || overlapType == OverlapType.HigherMinLowerMax)
            return true;
        // 12-16
        // 13-17
        // (13 - 12) > (16 - 12)
        //     1     >    4: false, which means in range, meaning overlapping
        if (overlapType == OverlapType.LowerMinLowerMax && !((against.min - range.min) > (range.max - range.min)))
            return true;
        // 12-16
        // 11-15
        // (15 - 12) < 0
        //     3     < 0: false, which means in range, meaning overlapping
        if (overlapType == OverlapType.HigherMinHigherMax && !((against.max - range.min) < 0))
            return true;
        return false;
    }

    static (ProductIDRange, ProductIDRange) TreatOverlap(ProductIDRange range, ProductIDRange against)
    {
        OverlapType overlapType = GetOverlapType(range, against);
        switch (overlapType)
        {
            case OverlapType.LowerMinHigherMax:
                // Get rid of 'against' as 'range' covers everything in the 'against' range
                against = SetBenign(against);
                break;
            case OverlapType.LowerMinLowerMax:
                // Get rid of 'against' and bring 'range' maximum up to 'against' maximum
                range.max = against.max;
                against = SetBenign(against);
                break;
            case OverlapType.HigherMinHigherMax:
                // Get rid of 'against' and bring 'range' minimum down to 'against' minimum
                range.min = against.min;
                against = SetBenign(against);
                break;
            case OverlapType.HigherMinLowerMax:
                // Get rid of 'against' and set 'range' values to the same as 'against'
                range.min = against.min;
                range.max = against.max;
                against = SetBenign(against);
                break;
        }
        return (range, against);
    }

    static ProductIDRange SetBenign(ProductIDRange range)
    {
        range.min = long.MinValue;
        range.max = long.MinValue;
        return range;
    }

    static bool IsBenign(ProductIDRange range)
    {
        return range.min == long.MinValue && range.max == long.MinValue;
    }
}

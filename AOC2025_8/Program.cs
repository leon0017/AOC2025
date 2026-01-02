
namespace AOC2025_8;

class Program
{
    static void Main(string[] args)
    {
        string[] input = File.ReadAllLines("/home/leon/AOC2025_8/input.txt");
        List<JunctionBox> boxes = [];
        List<Circuit> circuits = [];
        foreach (string line in input)
        {
            string[] positionsRaw = line.Split(",");
            boxes.Add(new JunctionBox(new Pos3D()
            {
                x = int.Parse(positionsRaw[0]),
                y = int.Parse(positionsRaw[1]),
                z = int.Parse(positionsRaw[2])
            }));
        }
        foreach (JunctionBox box in boxes)
        {
            var circuit = new Circuit([box]);
            box.circuit = circuit;
            circuits.Add(circuit);
        }

        System.Console.WriteLine("Getting boxes ordered by distance");
        var sortedList = ShortestDistanceBoxes(boxes);
        System.Console.WriteLine("Got boxes ordered by distance");
        // foreach (double i in sortedList.Keys)
            // System.Console.WriteLine(i);

        //int pairCount = 10; // for example
        int pairCount = 1000;
        bool pairUntil1Circuit = true; // Do Part2 if true
        int pairCounter = 0;
        int aLastX = 0, bLastX = 0;
        foreach (List<(JunctionBox, JunctionBox)> boxPairLists in sortedList.Values)
        {
            bool changes = false;
            if (boxPairLists.Count != 1) throw new NotSupportedException($"What {boxPairLists.Count}");
            foreach ((JunctionBox, JunctionBox) boxPair in boxPairLists)
            {
                JunctionBox a = boxPair.Item1;
                JunctionBox b = boxPair.Item2;

                int aCount = a.circuit.connections.Count;
                int bCount = b.circuit.connections.Count;
                bool ranIntoA = a.circuit.connections.Count != 1;
                bool ranIntoB = b.circuit.connections.Count != 1;
                bool sameCircuit = a.circuit == b.circuit;
                bool T = false;
                aLastX = a.pos.x;
                bLastX = b.pos.x;

                if (sameCircuit)
                {
                    // Do nothing, already joined
                }
                else if (ranIntoA && ranIntoB)
                {
                    if (a.circuit.connections.Count == 1 || b.circuit.connections.Count == 1) throw new NotSupportedException("Umm");
                    T = true;

                    // We've already handled these 2 junction boxes, transfer one circuit's boxes to the other
                    foreach (JunctionBox box in a.circuit.connections) if (b.circuit.connections.Contains(a)) throw new NotSupportedException("WHAT");
                    foreach (JunctionBox box in b.circuit.connections) if (a.circuit.connections.Contains(b)) throw new NotSupportedException("WHAT2");
                    circuits.Remove(b.circuit);
                    foreach (JunctionBox bBox in b.circuit.connections)
                    {
                        bBox.circuit = a.circuit;
                        a.circuit.connections.Add(bBox);
                        changes = true;
                    }
                }
                else if (ranIntoA && !ranIntoB || (!ranIntoA && !ranIntoB))
                {
                    // Move B to A
                    circuits.Remove(b.circuit);
                    a.circuit.connections.Add(b);
                    b.circuit = a.circuit;
                    changes = true;
                }
                else if (!ranIntoA && ranIntoB)
                {
                    // Move A to B
                    circuits.Remove(a.circuit);
                    b.circuit.connections.Add(a);
                    a.circuit = b.circuit;
                    changes = true;
                }
                else
                {
                    throw new NotSupportedException("How");
                }
                List<int> circuitSizes = [];
                circuits.ForEach(circuit => circuitSizes.Add(circuit.connections.Count));
                System.Console.WriteLine($"{boxPair.Item1.pos}({aCount}) and {boxPair.Item2.pos}({bCount}){(sameCircuit?"s":"")}{(T?"T":"")}: " + string.Join(", ", circuitSizes));
                // if (changes)
                // {

                if (pairUntil1Circuit)
                {
                    if (circuits.Count == 1)
                        goto escape;
                }
                else
                {
                    pairCounter++;
                    if (pairCounter >= pairCount)
                        goto escape;   
                }
                // }
            }
        }
escape:
        System.Console.WriteLine();
        System.Console.WriteLine($"Amount of circuits after {pairCounter} pairs is {circuits.Count}");

        circuits.Sort(new Comparison<Circuit>((a, b) => a.connections.Count.CompareTo(b.connections.Count)));

        for (int i = 0; i < circuits.Count; i++)
        {
            System.Console.WriteLine(circuits[i].connections.Count);
        }
        int answer;
        if (!pairUntil1Circuit) // Part 1
            answer = circuits[^1].connections.Count * circuits[^2].connections.Count * circuits[^3].connections.Count;
        else // Part 2
            answer = aLastX * bLastX;
        System.Console.WriteLine("Answer: " + answer);
    }

    // Returns ordered list by distance of junction box pairs
    static SortedList<double, List<(JunctionBox, JunctionBox)>> ShortestDistanceBoxes(List<JunctionBox> boxes)
    {
        SortedList<double, List<(JunctionBox, JunctionBox)>> sortedList = [];
        for (int i = 0; i < boxes.Count; i++)
        {
            JunctionBox box1 = boxes[i];
            for (int j = 0; j < boxes.Count; j++)
            {
                JunctionBox box2 = boxes[j];
                if (box2 != box1)
                {
                    bool newEntry = false;
                    double distance = box1.pos.Distance(box2.pos);
                    List<(JunctionBox, JunctionBox)>? boxesForKey;
                    if (sortedList.TryGetValue(distance, out List<(JunctionBox, JunctionBox)>? value))
                        boxesForKey = value;
                    else
                    {
                        boxesForKey = [];
                        newEntry = true;
                    }

                    bool containsBackwards = false;
                    foreach ((JunctionBox, JunctionBox) boxPair in boxesForKey)
                        if (boxPair.Item1 == box2 && boxPair.Item2 == box1)
                            containsBackwards = true;
                    if (!containsBackwards)
                        boxesForKey.Add((box1, box2));
                    if (newEntry)
                        sortedList.Add(distance, boxesForKey);
                }
            }
        }
        return sortedList;
    }

    public class Circuit(List<JunctionBox> connections)
    {
        public List<JunctionBox> connections = connections;
    }

    public class JunctionBox(Pos3D pos)
    {
        public Pos3D pos = pos;
        public Circuit circuit;
        public bool moved;
    }

    public struct Pos3D
    {
        public int x;
        public int y;
        public int z;

        public override readonly string ToString()
        {
            return $"{x},{y},{z}";
        }

        public readonly double Distance(Pos3D pos)
        {
            return Math.Sqrt(Math.Pow(x - pos.x, 2) + Math.Pow(y - pos.y, 2) + Math.Pow(z - pos.z, 2));
        }
    }
}

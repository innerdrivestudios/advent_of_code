// Solution for https://adventofcode.com/2026/day/1 (Ctrl+Click in VS to follow link)

// In visual studio you can modify what input file will be loaded by going to Debug/Debug Properties
// and specifying its path and filename as a command line argument, e.g. "$(SolutionDir)input" 
// This value will be processed and passed to the built-in args[0] variable

// ** Your input: a list of numbers

long[] numbers = ParseUtils.FileToArrayOf<long>(args[0], Environment.NewLine);

// Part 1:

Dictionary<long, int> numberToOccuranceCount = new();

foreach (var num in numbers) {
    numberToOccuranceCount[num] = numberToOccuranceCount.GetValueOrDefault(num, 0) + 1;
}

List<long> mostCommonIds = numberToOccuranceCount.OrderByDescending(x => x.Value).Select (x => x.Key).Take(3).ToList();
Console.WriteLine("Part 1:" + mostCommonIds.Aggregate(1l, (x,y) => x * y));

// Part 2:

List<long> leastCommonIds = numberToOccuranceCount.OrderBy(x => x.Value).Select(x => x.Key).Take(3).ToList();
Console.WriteLine("Part 2:" + leastCommonIds.Aggregate(1l, (x, y) => x * y));



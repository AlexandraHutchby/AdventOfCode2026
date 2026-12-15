Console.WriteLine("Hello, World!");


var inputValue = ReadInput();

var uniqueIds = inputValue.Distinct(); // gives us all the unique values.

var counts = new Dictionary<int, int>();

foreach(var input in inputValue)
{
    if(counts.ContainsKey(input)){
        counts[input]++;
        continue;
    }

    counts.Add(input, 1 );
}

var topThree = counts.OrderBy(x => x.Value).Take(3).Select(x => x.Key);

var total = 1;
foreach(var val in topThree)
{
    total *= val;
}

Console.WriteLine(total);

int[] ReadInput()
{
    // read the input
    var useSample = false;

    var input = File.ReadAllLines(useSample ? "sample-input.txt" : "input.txt");

    return input.Select(x => int.Parse(x)).ToArray();
}
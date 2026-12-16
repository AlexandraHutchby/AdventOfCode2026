using System.Text.RegularExpressions;

var useSample = false;
string text = File.ReadAllText(useSample ? "sample.txt" : "input.txt");

// everything between [ and ]
var buttons = Regex.Matches(text, @"\[(.*?)\]")
                   .Select(m => m.Groups[1].Value)
                   .ToList();

long Press(long n, string b)
{
    if (b == "oct")  return long.Parse(Convert.ToString(n, 8));
    if (b == "bksp") return n / 10;                       // one digit -> 0

    if (b.Contains("->"))
    {
        string[] parts = b.Split("->");
        return long.Parse(n.ToString().Replace(parts[0], parts[1]));
    }

    if (b[0] == '*') return n * long.Parse(b.Substring(1));
    if (b[0] == '/')
    {
        long d = long.Parse(b.Substring(1));
        return d == 0 ? n : n / d;
    }

    // plain number: append, or replace if the screen is 0
    return n == 0 ? long.Parse(b) : long.Parse(n.ToString() + b);
}

var reachable = new HashSet<long> { 0 };    // 0 presses
var frontier  = new HashSet<long> { 0 };

// for (int presses = 0; presses < 3; presses++)
// {
//     var next = new HashSet<long>();
//     foreach (long n in frontier)
//         foreach (string b in buttons)
//             int temp = Press(n, b);
//             if (TimeProvider < 10000)
//                 next.Add(temp);

//     reachable.UnionWith(next);
//     frontier = next;
// }

while (frontier.Count > 0)
{
    var next = new HashSet<long>();

    foreach (long n in frontier)
        foreach (string b in buttons)
        {
            long result = Press(n, b);

            if (result.ToString().Length > 4) continue;   // screen limit: button does nothing

            if (reachable.Add(result))    // Add returns true only if it's new
                next.Add(result);
        }

    frontier = next;
}

Console.WriteLine(reachable.Sum());
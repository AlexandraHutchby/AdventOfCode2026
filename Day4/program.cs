var useSample = false;

string[] lines = File.ReadAllLines(useSample ? "sample.txt" : "input.txt");

int total_instructions = 0;

foreach (string line in lines)
{
    for (int p = 1; p <= lines.Length; p++)
    {
        char[] slots = new char[p];

        bool ok = true;

        for (int k = 0; k < line.Length && ok; k++)
        {
            if(line[k] == '?') continue;

            int s = k % p;
            if (slots[s] == '\0') slots[s] = line[k];
            else if(slots[s] != line[k]) ok = false;
        }

        if (ok)
        {
            string pattern = new string(slots).Replace('\0', '?');
            Console.WriteLine($"{line} -> {p} ({pattern})");
            total_instructions += p;
            break;
        }
    }
}

Console.WriteLine(total_instructions);
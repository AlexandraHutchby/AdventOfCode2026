var useSample = false;

string text = File.ReadAllText(useSample ? "sample.txt" : "input.txt").Replace("\r", "").Replace("\n", "");

//int total_instructions = 0;

for (int p = 1; p <= text.Length; p++)
{
    char[] slots = new char[p];

    bool ok = true;

    for (int k = 0; k < text.Length && ok; k++)
    {
        if(text[k] == '?') continue;

        int s = k % p;
        if (slots[s] == '\0') slots[s] = text[k];
        else if(slots[s] != text[k]) ok = false;
    }

    if (ok)
    {
        string pattern = new string(slots).Replace('\0', '?');
        Console.WriteLine(p);
        break;
    }
}

//Console.WriteLine(total_instructions);
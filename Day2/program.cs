var inputValue = ReadInput();

var total_steps = 0;
var current_step = 0;

var pattern = new Dictionary<char, int>()
{
    {'r', 0},
    {'o', 1},
    {'y', 2},
    {'g', 3},
    {'b', 4},
    {'v', 5}
};

foreach(var character in inputValue)
{
    int new_step = pattern[character];
    if(new_step <= current_step)
    {
        total_steps += new_step - current_step + 6;
    }
    else
    {
        total_steps += new_step - current_step;
    }
    current_step = new_step;
}

Console.WriteLine(total_steps);

string ReadInput()
{
    // read the input
    var useSample = false;

    var input = File.ReadAllText(useSample ? "sample.txt" : "input.txt");

    return input;
}

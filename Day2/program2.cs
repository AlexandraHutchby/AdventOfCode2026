var inputValue = ReadInput();

var total_steps = 0;
var values = 0;

var pattern = new Dictionary<char, int>()
{
    {'r', 0},
    {'o', 1},
    {'y', 2},
    {'g', 3},
    {'b', 4},
    {'v', 5}
};

var numbers = new Dictionary<int, int>()
{
    {0, 0},
    {1, 0},
    {2, 0},
    {3, 0},
    {4, 0},
    {5, 0},
};

int current_step;
int new_step;
foreach(var character in inputValue)
{
    current_step = pattern[character];
    numbers[current_step] += 1;
    values += 1;
}

current_step = 0;
var max = 6;
Console.WriteLine(total_steps);
while (values > 0)
{
    do
    {
        new_step = current_step + max;
        if(new_step > 5)
        {
            new_step -= 6;
        }
        if (numbers[new_step] > 0)
        {
            total_steps += max;
            current_step = new_step;
            numbers[new_step] -= 1;
            max = 6;
            values -= 1;
        }else
        {
            max -= 1;
        }
    }while(max > 0);
    Console.WriteLine(total_steps);
}

Console.WriteLine(total_steps);

string ReadInput()
{
    // read the input
    var useSample = false;

    var input = File.ReadAllText(useSample ? "sample.txt" : "input.txt");

    return input;
}

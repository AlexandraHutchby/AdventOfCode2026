using Microsoft.VisualBasic;

var useSample = false;

string[] lines = File.ReadAllLines(useSample ? "sample.txt" : "input.txt");
int rows = lines.Length;
int cols = lines[0].Length;

int number_of_squares = 0;

bool isHash(int r, int c) => r >= 0 && r < rows && c >= 0 && c < cols && lines[r][c] == '#';

for (int i = 0; i < rows; i++)
{
    for (int j = 0; j < cols; j++)
    {
        if (lines[i][j] != '#') continue;

        // int maxSize = Math.Min(rows - 1 - i, cols - 1 - j);
        // for (int size = 1; size <= maxSize; size++)
        // {
        //     if(lines[i][j + size] == '#' && lines[i + size][j] == '#' && lines[i + size][j + size] == '#')
        //     {
        //         number_of_squares++;
        //     }
        // }

        for (int a = 0; a < rows; a++)
        {
            for (int b = 1; b < cols; b++)
            {
                if (isHash(i + a, j + b) && isHash(i + b, j - a) && isHash(i + a + b, j + b - a))
                {
                    number_of_squares ++;
                }
            }
        }
    }
}

Console.WriteLine(number_of_squares);
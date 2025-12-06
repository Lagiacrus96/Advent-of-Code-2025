namespace AoC2025.Days;

public class Day1
{
    public static void Evaluate()
    {
        //Part 1
        string[] rows = File.ReadAllLines("C:\\Users\\mattm\\repos\\AdventOfCode\\Day1\\Day1\\input.txt");
        var position = 50;
        var ticks = 0;

        foreach (string row in rows)
        {
            var letter = row[0];
            var number = int.Parse(row.Substring(1));

            if (letter == 'L')
            {
                position -= number;
            }
            else
            {
                position += number;
            }

            if (position % 100 == 0)
            {
                ticks++;
            }
        }

        Console.WriteLine("The password for part 1 is: " + ticks);

        //Part 2
        position = 50;
        ticks = 0;
    
        foreach (var row in rows)
        {
            var letter = row[0];
            var number = int.Parse(row.Substring(1));
    
            for (int i = 0; i < number; i++)
            {
                if (letter is 'L')
                {
                    position--;
                    if (position is 0 or -100)
                    {
                        ticks++;
                        position = 0;
                    }
                }
                else
                {
                    position++;
                    if (position is 0 or 100)
                    {
                        ticks++;
                        position = 0;
                    }
                }
            }
        }

        Console.WriteLine("The password for part 2 is: " + ticks);
    }
}
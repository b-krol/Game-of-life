namespace GameOfLife;

public static class UserInteraction
{
    public static (int, int) AskForBoardSize()
    {
        return (AskForSize("wysokość"), AskForSize("szerokość"));
    }

    private static int AskForSize(string x)
    {
        string input;
        while (true)
        {
            Console.Write($"Podaj {x} planszy: ");
            input = Console.ReadLine();
            if (int.TryParse(input, out int size))
            {
                return size;
            }
        }
    }
}
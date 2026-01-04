namespace GameOfLife;

public class Rendering
{
    public static void RenderBoard(GameBoard gameBoard)
    {
        Console.Clear();
        DrawRectangle(gameBoard.Height, gameBoard.Width, gameBoard.GetBoard());
    }

    private static void DrawRectangle(int height, int width, bool[,] board)
    {
        for (int i = 0; i < height + 2; i++)
        {
            for (int j = 0; j < width + 2; j++)
            {
                if (i == 0 || i == height + 1 || j == 0 || j == width + 1)
                {
                    Console.Write('#');
                }
                else
                {
                    if (board[i - 1, j - 1])
                    {
                        Console.Write('■');
                    }
                    else
                    {
                        Console.Write(' ');
                    }
                }
            }
            Console.WriteLine();
        }
    }
}
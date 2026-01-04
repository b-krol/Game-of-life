namespace GameOfLife;

public class GameBoard
{
    public int Height {get; set;}
    public int Width {get; set;}
    
    public GameBoard(int height, int width)
    {
        this.Height = height;
        this.Width = width;
        _board = new bool[height, width];
        InitBoard();
    }
    
    private bool[,] _board;

    public bool[,] GetBoard() => _board;

    private void InitBoard()
    {
        for (int i = 0; i < Height; i++)
        {
            for (int j = 0; j < Width; j++)
            {
                bool solid = Random.Shared.Next(0, 2) % 2 == 0;
                _board[i, j] = solid;
            }
        }
    }

    public void UpdateGameState()
    {
        bool[,] newBoard = new bool[Height, Width];
        for (int i = 0; i < Height; i++)
        {
            for (int j = 0; j < Width; j++)
            {
                var trueNeighbours = CalculateNeighbors(i, j);
                if (_board[i, j])
                {
                    newBoard[i, j] = trueNeighbours == 2 || trueNeighbours == 3;
                }
                else
                {
                    newBoard[i, j] = trueNeighbours == 3;
                }
            }
        }
        _board = newBoard;
    }

    private int CalculateNeighbors(int x, int y)
    {
        int trueCounter = 0;
        for (int l = -1; l <= 1; l++)
        {
            for (int k = -1; k <= 1; k++)
            {
                if(l == 0 && k == 0)
                    continue;
                if (_board[(x + l + Height) % Height, (y + k + Width) % Width])
                {
                    trueCounter++;
                }
            }
        }
        return trueCounter;
    }
}
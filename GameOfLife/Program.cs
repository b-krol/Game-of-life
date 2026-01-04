// See https://aka.ms/new-console-template for more information

using GameOfLife;

var size = UserInteraction.AskForBoardSize();
var gameBoard = new GameBoard(size.Item1, size.Item2);

while (true)
{
    Thread.Sleep(200);
    gameBoard.UpdateGameState();
    Rendering.RenderBoard(gameBoard);
}
using System;
using Globols;
using logic;
namespace consoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {   
            chessBoardManipulation game = new chessBoardManipulation();

            game.StartMatch();

            print(game.GetChessboard(), game.GetActivePlayer());

            do
            {
                int x;
                int y;

                Console.Write("Enter X: ");
                while (!int.TryParse(Console.ReadLine(), out x))
                {
                    Console.Write("Invalid number. Enter X again: ");
                }

                Console.Write("Enter Y: ");
                while (!int.TryParse(Console.ReadLine(), out y))
                {
                    Console.Write("Invalid number. Enter Y again: ");
                }

                game.ClickTile(game.GetChessboard().board[x, y]);
                Console.WriteLine(game.GetSelectedTile());
                print(game.GetChessboard(), game.GetActivePlayer());
            }
            while (true);
        }

        static void print(ChessBoard board, int activePlayer)
        {
            Console.WriteLine(activePlayer);
            for (int i = 0; i < 8; i++)
            {
                string printline = "";
                for (int j = 0; j < 8; j++)
                {
                    printline += board.board[i, j];
                }
                Console.WriteLine(printline);
            }
        }
    }


}
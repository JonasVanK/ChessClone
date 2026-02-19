using Globols;
using logic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ChessWpf;
/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private chessBoardManipulation game;
    public MainWindow()
    {
        InitializeComponent();

        game = new chessBoardManipulation();
        game.StartMatch();
        CreateBoard();
        UpdateBoard();
    }
    private void CreateBoard()
    {
        for (int row = 0; row < 8; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                Button btn = new Button();

                btn.Tag = new Point(row, col);

                btn.Click += Tile_Click;

                btn.Background =
                    (row + col) % 2 == 0
                    ? Brushes.Beige
                    : Brushes.Brown;

                Grid.SetRow(btn, row);
                Grid.SetColumn(btn, col);

                ChessGrid.Children.Add(btn);
            }
        }
    }
    private void Tile_Click(object sender, RoutedEventArgs e)
    {
        Button btn = (Button)sender;
        Point p = (Point)btn.Tag;

        int row = (int)p.X;
        int col = (int)p.Y;

        game.ClickTile(game.GetChessboard().board[row, col]);

        UpdateBoard();
    }
    private void UpdateBoard()
    {
        Tile selected = game.GetSelectedTile();
        List<Tile> availableTiles = game.GetAvailableTiles();
        Tile[,] board = game.GetChessboard().board;
        Tile[] lastMove = game.GetLastMove();
        foreach (Button btn in ChessGrid.Children)
        {
            Point p = (Point)btn.Tag;
            int row = (int)p.X;
            int col = (int)p.Y;

            btn.Content = board[row, col]?.ToString();
            btn.Background =
                (row + col) % 2 == 0
                ? Brushes.LightGreen
                : Brushes.DarkGreen;
            Tile currentTile = board[row, col];
            if (currentTile != null && currentTile.piece != null)
            {
                btn.Foreground = currentTile.piece.player == 1
                ? Brushes.Black
                : Brushes.White;
            }

            if (lastMove.Contains(currentTile))
            {
                btn.Background = Brushes.LimeGreen;
            }


            if (selected != null &&
                selected.x == row &&
                selected.y == col)
            {
                btn.Background = Brushes.Yellow;
            }
            else if (availableTiles.Any(t => t.x == row && t.y == col))
            {
                btn.Background = (row + col) % 2 == 0
                ? Brushes.Red
                : Brushes.DarkRed;
            }
        }
    }
}
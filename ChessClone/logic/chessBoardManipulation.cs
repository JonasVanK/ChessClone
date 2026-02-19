using Globols;
using Globols.pieces;

namespace logic;
public class chessBoardManipulation
{
    private ChessBoard board;
    private int activePlayer;
    private Tile? SelectedTile;
    private List<Tile> availableTiles;
    private Tile[] lastMove = new Tile[2];

    public void StartMatch()
    {
        board = new ChessBoard();
        activePlayer = 0;
        availableTiles = new List<Tile>();
    }

    public void Move(Tile fromTile, Tile targetTile)
    {
        bool endGame = targetTile.piece?.pieceType == PieceType.KING;

        if (IsEnPassant(fromTile, targetTile))
        {
            board.SetTile(null, board.board[fromTile.x, targetTile.y]);
        }
        if (IsCastle(fromTile, targetTile))
        {
            int direction = Math.Sign(fromTile.y - targetTile.y);
            ChessPiece rook;
            if (direction > 0)
            {
                rook = board.board[fromTile.x, 0].piece;
                board.SetTile(null, board.board[fromTile.x, 0]);
            }
            else
            {
                rook = board.board[fromTile.x, 7].piece;
                board.SetTile(null, board.board[fromTile.x, 7]);
            }
            board.SetTile(rook, board.board[fromTile.x, targetTile.y + direction]);

        }
        fromTile.piece.Move(fromTile, targetTile);
        board.SetTile(fromTile.piece, targetTile);
        board.SetTile(null, fromTile);
        lastMove[0] = fromTile;
        lastMove[1] = targetTile;
        NextPlayer();
        ClearTurn();
        if (endGame)
        {
            StartMatch();
        }
        return;
    }

    public ChessBoard GetChessboard()
    {
        return board;
    }

    public int GetActivePlayer()
    {
        return activePlayer;
    }

    public Tile? GetSelectedTile()
    {
        return SelectedTile;
    }
    public List<Tile> GetAvailableTiles()
    {
        return availableTiles;
    }

    public Tile[] GetLastMove()
    {
        return lastMove;
    }

    public void ClickTile(Tile tile)
    {
        if (SelectedTile != null)
        {
            
            if (availableTiles.Contains(tile))
            {
                Move(SelectedTile, tile);
            }else
            {
                ResetTile();
            }
        }
        else
        {
            if(IsTileOccupiedByPlayer(tile, activePlayer))
            {
                SelectedTile = tile;
                availableTiles = GetAllAvailableTilesToAttack(SelectedTile, board);
            }
        }
    }

    private void NextPlayer()
    {
        activePlayer = (activePlayer + 1) % 2;
    }

    private bool IsValidMove(Tile selectedTile, Tile targetTile)
    {
        if (selectedTile.Equals(targetTile))
        {
            return false;
        }
        if (selectedTile.piece != null)
        {
            return selectedTile.piece.IsValidMove(selectedTile, targetTile, board);
        }
        return true;
    }
    private void ResetTile()
    {
        SelectedTile = null;
        availableTiles.Clear();
    }

    private bool IsTileOccupiedByPlayer(Tile tile, int player)
    {
        return tile.piece?.player == player;
    }
    private void ClearTurn()
    {
        SelectedTile = null;
        availableTiles.Clear();
    }
    private bool IsCastle(Tile fromTile, Tile targetTile)
    {
        if (fromTile.piece != null && fromTile.piece.pieceType.Equals(PieceType.KING))
        {
            return Math.Abs(fromTile.y - targetTile.y) == 2;
        }
        return false;
    }
    private bool IsEnPassant(Tile fromTile, Tile targetTile)
    {
        if (fromTile.piece is Pawn && targetTile.piece == null && fromTile.y != targetTile.y)
        {
            return true;
        }
        return false;
    }

    private List<Tile> GetAllAvailableTilesToAttack(Tile attacker, ChessBoard board)
    {
        List<Tile> result = new List<Tile>();
        Tile[,] tileBoard = board.board;
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                if (IsValidMove(attacker, tileBoard[i,j]))
                {
                    result.Add(tileBoard[i,j]);
                }
            }
        }
        return result;
    }
}

namespace Globols.pieces;
public class King : ChessPiece
{
    public bool Moved {  get; set; }
    public override bool IsValidMove(Tile fromTile, Tile targetTile, ChessBoard board)
    {
        if (fromTile.Equals(targetTile))
        {
            return false;
        }
        if (targetTile.piece?.player == base.player)
        {
            return false;
        }

        int xDiffrence = Math.Abs(targetTile.x - fromTile.x);
        int yDiffrence = Math.Abs(targetTile.y - fromTile.y);

        if (xDiffrence < 2 && yDiffrence < 2)
        {
            return PathClearHelper.IsPathClear(fromTile, targetTile, board);
        }
        if (xDiffrence == 0 && yDiffrence == 2)
        {
            Tile rookTile;
            if (fromTile.y > targetTile.y)
            {
                rookTile = board.board[fromTile.x, 0];
            }
            else
            {
                rookTile = board.board[fromTile.x, 7];
            }
            return CanCastle(fromTile, rookTile, board);
        }
        return false;
    }
    public override void Move(Tile from, Tile to)
    {
        Moved = true;
    }
    private bool CanCastle(Tile kingTile, Tile rookTile, ChessBoard board)
    {
        if (Moved)
        {
            return false;
        }
        int direction = Math.Sign(rookTile.y - kingTile.y);

        int y = kingTile.y + direction;

        while (y != rookTile.y)
        {
            if (board.board[kingTile.x, y].piece != null)
                return false;

            y += direction;
        }
        if(!PathClearHelper.IsPathClear(kingTile, rookTile, board))
        {
            return false;
        }

        if (board.IsTileUnderAttack(kingTile, player))
        {
            return false;
        }
            
        for (int i = 1; i <= 2; i++)
        {
            Tile checkTile = board.board[kingTile.x, kingTile.y + direction * i];

            if (board.IsTileUnderAttack(checkTile, player))
                return false;
        }

        return true;
    }
}

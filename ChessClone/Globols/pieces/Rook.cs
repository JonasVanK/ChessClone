namespace Globols.pieces;
public class Rook : ChessPiece
{
    public bool Moved { get; set; }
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

        if (fromTile.x == targetTile.x || fromTile.y == targetTile.y)
        {
            return PathClearHelper.IsPathClear(fromTile, targetTile, board);
        }
        return false;
    }
    public override void Move(Tile from, Tile to)
    {
        Moved = true;
    }
}

namespace Globols.pieces;
public class Bisshop : ChessPiece
{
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

        if (xDiffrence == yDiffrence)
        {
            return PathClearHelper.IsPathClear(fromTile, targetTile, board);
        }
        return false;
    }
}

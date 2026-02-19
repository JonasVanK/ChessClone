namespace Globols.pieces;
public class Knight : ChessPiece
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
        
        if (Math.Abs(targetTile.x - fromTile.x) == 2 && Math.Abs(targetTile.y - fromTile.y) == 1 || Math.Abs(targetTile.x - fromTile.x) == 1 && Math.Abs(targetTile.y - fromTile.y) == 2)
        {
            return true;
        }
        return false;
    }
}

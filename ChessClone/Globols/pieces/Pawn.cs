namespace Globols.pieces;
public class Pawn : ChessPiece
{
    public bool DoubleMoved { get; set; }
    public bool CanDoubleMove { get; set; } = true;

    public override bool IsValidMove(Tile fromTile, Tile targetTile, ChessBoard board)
    {
        int validMove = 1 - 2 * player;
        if (fromTile.Equals(targetTile))
        {
            return false;
        }
        if (targetTile.piece == null)
        {
            if (targetTile.x == fromTile.x + validMove && targetTile.y == fromTile.y)
            {
                return true;
            }
            if (CanDoubleMove && targetTile.x == fromTile.x + validMove * 2 && targetTile.y == fromTile.y)
            {
                if (board.board[fromTile.x + validMove, fromTile.y].piece != null)
                {
                    return false;
                }
                return true;
            }
            if (targetTile.x == fromTile.x + validMove && Math.Abs(targetTile.y - fromTile.y) == 1)
            {
                Tile enpassantTile = board.board[fromTile.x, targetTile.y];
                if (enpassantTile.piece is Pawn && base.IsOpponentPiece(enpassantTile) && ((Pawn)enpassantTile.piece).DoubleMoved)
                {
                    return true;
                }

            }
        }
        else
        {
            if (targetTile.x == fromTile.x + validMove && Math.Abs(targetTile.y - fromTile.y) == 1)
            {
                if (base.IsOpponentPiece(targetTile))
                {
                    return true;
                }
            }

        }
        
        return false;
    }
    public override void Move(Tile from, Tile to)
    {
        if (Math.Abs(from.x - to.x) == 2)
        {
            DoubleMoved = true;
        }
        else
        {
            DoubleMoved = false;
        }
        CanDoubleMove = false;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Globols;
public class ChessPiece
{
    public PieceType pieceType {  get; set; }
    public int player {  get; set; }
    public virtual bool IsValidMove(Tile fromTile, Tile targetTile, ChessBoard board)
    {
        int validMove = 1 - 2 * player;
        if (fromTile.Equals(targetTile))
        {
            return false;
        }
        if (targetTile.x == fromTile.x + validMove && targetTile.y == fromTile.y)
        {
            return true;
        }
        return false;
    }
    public override string ToString()
    {
        return pieceType.ToString().Substring(0, 1);
    }

    public virtual void Move(Tile from, Tile to)
    {

    }
    public bool IsOpponentPiece(Tile targetTile)
    {
        return player != targetTile.piece.player;
    }
}

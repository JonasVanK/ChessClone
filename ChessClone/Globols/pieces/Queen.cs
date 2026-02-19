using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Globols.pieces;
public class Queen : ChessPiece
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

        if (fromTile.x == targetTile.x || fromTile.y == targetTile.y)
        {
            return PathClearHelper.IsPathClear(fromTile, targetTile, board);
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Globols;
public static class PathClearHelper
{
    public static bool IsPathClear(Tile fromTile, Tile targetTile, ChessBoard board)
    {
        int xDirection = Math.Sign(targetTile.x - fromTile.x);
        int yDirection = Math.Sign(targetTile.y - fromTile.y);

        int x = fromTile.x + xDirection;
        int y = fromTile.y + yDirection;

        while (x != targetTile.x || y != targetTile.y)
        {
            if (board.board[x, y].piece != null)
                return false;

            x += xDirection;
            y += yDirection;
        }

        return true;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Globols;
public class Tile
{
    public int x;
    public int y;
    public ChessPiece? piece;

    public Tile(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public void setChesspiece(ChessPiece? piece)
    {
        this.piece = piece;
    }

    public override string ToString()
    {
        if (piece == null)
        {
            return "";
        }
        return piece.ToString();
    }
}

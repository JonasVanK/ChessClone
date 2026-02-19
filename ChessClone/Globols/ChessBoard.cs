using Globols.pieces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Globols;
public class ChessBoard
{
    public Tile[,] board {  get; }
    public ChessBoard()
    {
        board = new Tile[8,8];
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                board[i, j] = new Tile(i,j);
            }
        }

        for (int i = 0;i < 8; i++)
        {
            board[1,i].setChesspiece(new Pawn { pieceType = PieceType.PAWN, player = 0 });
            board[6,i].setChesspiece(new Pawn { pieceType = PieceType.PAWN, player = 1 });
            switch (i)
            {
                case 0:
                case 7:
                    board[0, i].setChesspiece(new Rook { pieceType = PieceType.ROOK, player = 0 });
                    board[7, i].setChesspiece(new Rook { pieceType = PieceType.ROOK, player = 1 });
                    break;
                case 1:
                case 6:
                    board[0, i].setChesspiece(new Knight { pieceType = PieceType.KNIGHT, player = 0 });
                    board[7, i].setChesspiece(new Knight { pieceType = PieceType.KNIGHT, player = 1 });
                    break;
                case 2:
                case 5:
                    board[0, i].setChesspiece(new Bisshop { pieceType = PieceType.BISSHOP, player = 0 });
                    board[7, i].setChesspiece(new Bisshop { pieceType = PieceType.BISSHOP, player = 1 });
                    break;
                case 3:
                    board[0, i].setChesspiece(new Queen { pieceType = PieceType.QUEEN, player = 0 });
                    board[7, i].setChesspiece(new Queen { pieceType = PieceType.QUEEN, player = 1 });
                    break;
                case 4:
                    board[0, i].setChesspiece(new King { pieceType = PieceType.KING, player = 0 });
                    board[7, i].setChesspiece(new King { pieceType = PieceType.KING, player = 1 });
                    break;
            }
        }
    }
    public void SetTile(ChessPiece? piece, Tile tile) {
        tile.setChesspiece(piece);
    }
    public bool IsTileUnderAttack(Tile tile, int defendingPlayer)
    {
        foreach (Tile t in board)
        {
            if (t.piece != null && t.piece.player != defendingPlayer)
            {
                if (t.piece.IsValidMove(t, tile, this))
                    return true;
            }
        }
        return false;
    }
}

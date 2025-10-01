
using System.Collections.Generic;
using UnityEngine;

namespace ChessGame
{
    public enum PieceType
    {
        King,
        Queen,
        Rook,
        Bishop,
        Knight,
        Pawn
    }

    public enum PieceColor
    {
        White,
        Black
    }

    public abstract class ChessPiece : MonoBehaviour
    {
        [Header("Piece Properties")]
        public PieceType pieceType;
        public PieceColor pieceColor;

        [Header("Position")]
        public int currentRow = 0;
        public int currentColumn = 0;

        protected bool hasMoved = false;
        protected ChessBoard chessBoard;

        protected virtual void Start()
        {
            chessBoard = FindObjectOfType<ChessBoard>();
            if (chessBoard != null)
            {
                chessBoard.RegisterPiece(this, currentRow, currentColumn);
            }
        }

        // Abstract method that each piece must implement
        public abstract List<Vector2Int> GetLegalMoves(ChessPiece[,] board);

        // Helper method to check if a position is within board bounds
        protected bool IsValidPosition(int row, int col)
        {
            return row >= 0 && row < 8 && col >= 0 && col < 8;
        }

        // Helper method to check if a square is empty
        protected bool IsSquareEmpty(ChessPiece[,] board, int row, int col)
        {
            return board[row, col] == null;
        }

        // Helper method to check if a square contains an enemy piece
        protected bool IsEnemyPiece(ChessPiece[,] board, int row, int col)
        {
            if (board[row, col] == null) return false;
            return board[row, col].pieceColor != this.pieceColor;
        }

        // Helper method to check if a square contains a friendly piece
        protected bool IsFriendlyPiece(ChessPiece[,] board, int row, int col)
        {
            if (board[row, col] == null) return false;
            return board[row, col].pieceColor == this.pieceColor;
        }

        // Method to move piece to new position
        public virtual void MoveTo(int newRow, int newCol)
        {
            currentRow = newRow;
            currentColumn = newCol;
            hasMoved = true;
        }

        // Method called when piece is selected
        public virtual void OnPieceSelected()
        {
            if (chessBoard != null)
            {
                chessBoard.HighlightLegalMoves(this);
            }
        }
    }
}

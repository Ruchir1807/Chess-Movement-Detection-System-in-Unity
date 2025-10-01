using System.Collections.Generic;
using UnityEngine;

namespace ChessGame
{
    public class King : ChessPiece
    {
        private static readonly Vector2Int[] kingDirections = {
            new Vector2Int(-1, -1), new Vector2Int(-1, 0), new Vector2Int(-1, 1),
            new Vector2Int(0, -1), new Vector2Int(0, 1),
            new Vector2Int(1, -1), new Vector2Int(1, 0), new Vector2Int(1, 1)
        };

        private void Awake()
        {
            pieceType = PieceType.King;
        }

        public override List<Vector2Int> GetLegalMoves(ChessPiece[,] board)
        {
            List<Vector2Int> legalMoves = new List<Vector2Int>();
            foreach (Vector2Int direction in kingDirections)
            {
                int newRow = currentRow + direction.x;
                int newCol = currentColumn + direction.y;
                if (IsValidPosition(newRow, newCol))
                {
                    if (IsSquareEmpty(board, newRow, newCol) || IsEnemyPiece(board, newRow, newCol))
                    {
                        if (!WouldBeInCheck(board, newRow, newCol))
                        {
                            legalMoves.Add(new Vector2Int(newRow, newCol));
                        }
                    }
                }
            }
            return legalMoves;
        }

        private bool WouldBeInCheck(ChessPiece[,] board, int row, int col)
        {
            // Clone the board for simulation
            ChessPiece[,] tempBoard = (ChessPiece[,])board.Clone();
            tempBoard[row, col] = this;
            tempBoard[currentRow, currentColumn] = null;
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    ChessPiece piece = tempBoard[i, j];
                    if (piece != null && piece.pieceColor != this.pieceColor && piece.pieceType != PieceType.King)
                    {
                        List<Vector2Int> enemyMoves = piece.GetLegalMoves(tempBoard);
                        foreach (Vector2Int move in enemyMoves)
                        {
                            if (move.x == row && move.y == col)
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        // --- Selection and Highlighting Logic ---
        private void OnMouseDown()
        {
            ChessBoardPlacementHandler.Instance.ClearHighlights();
            ChessPiece[,] board = ChessGameManager.Instance.GetCurrentBoardState();
            List<Vector2Int> moves = GetLegalMoves(board);

            foreach (var move in moves)
            {
                bool isCapture = IsEnemyPiece(board, move.x, move.y);
                ChessBoardPlacementHandler.Instance.Highlight(move.x, move.y, isCapture);
            }
        }
    }
}

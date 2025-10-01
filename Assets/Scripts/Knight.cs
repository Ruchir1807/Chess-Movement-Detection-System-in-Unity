using System.Collections.Generic;
using UnityEngine;

namespace ChessGame
{
    public class Knight : ChessPiece
    {
        private static readonly Vector2Int[] knightMoves = {
            new Vector2Int(-2, -1), new Vector2Int(-2, 1),
            new Vector2Int(-1, -2), new Vector2Int(-1, 2),
            new Vector2Int(1, -2),  new Vector2Int(1, 2),
            new Vector2Int(2, -1),  new Vector2Int(2, 1)
        };

        private void Awake()
        {
            pieceType = PieceType.Knight;
        }

        public override List<Vector2Int> GetLegalMoves(ChessPiece[,] board)
        {
            List<Vector2Int> legalMoves = new List<Vector2Int>();

            foreach (Vector2Int move in knightMoves)
            {
                int newRow = currentRow + move.x;
                int newCol = currentColumn + move.y;

                if (IsValidPosition(newRow, newCol))
                {
                    if (IsSquareEmpty(board, newRow, newCol) || IsEnemyPiece(board, newRow, newCol))
                    {
                        legalMoves.Add(new Vector2Int(newRow, newCol));
                    }
                }
            }

            return legalMoves;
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

using System.Collections.Generic;
using UnityEngine;

namespace ChessGame
{
    public class Queen : ChessPiece
    {
        private static readonly Vector2Int[] queenDirections = {
            // Rook directions (horizontal and vertical)
            new Vector2Int(-1, 0), new Vector2Int(1, 0),
            new Vector2Int(0, -1), new Vector2Int(0, 1),
            // Bishop directions (diagonal)
            new Vector2Int(-1, -1), new Vector2Int(-1, 1),
            new Vector2Int(1, -1),  new Vector2Int(1, 1)
        };

        private void Awake()
        {
            pieceType = PieceType.Queen;
        }

        public override List<Vector2Int> GetLegalMoves(ChessPiece[,] board)
        {
            List<Vector2Int> legalMoves = new List<Vector2Int>();

            foreach (Vector2Int direction in queenDirections)
            {
                for (int distance = 1; distance < 8; distance++)
                {
                    int newRow = currentRow + (direction.x * distance);
                    int newCol = currentColumn + (direction.y * distance);

                    if (!IsValidPosition(newRow, newCol))
                    {
                        break; // Out of bounds
                    }

                    if (IsSquareEmpty(board, newRow, newCol))
                    {
                        legalMoves.Add(new Vector2Int(newRow, newCol));
                    }
                    else if (IsEnemyPiece(board, newRow, newCol))
                    {
                        legalMoves.Add(new Vector2Int(newRow, newCol)); // Can capture
                        break; // Can't move past this piece
                    }
                    else
                    {
                        break; // Blocked by friendly piece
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

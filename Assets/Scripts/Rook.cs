using System.Collections.Generic;
using UnityEngine;

namespace ChessGame
{
    public class Rook : ChessPiece
    {
        private static readonly Vector2Int[] rookDirections = {
            new Vector2Int(-1, 0), // Up
            new Vector2Int(1, 0),  // Down
            new Vector2Int(0, -1), // Left
            new Vector2Int(0, 1)   // Right
        };

        private void Awake()
        {
            pieceType = PieceType.Rook;
        }

        // Returns a list of legal move positions for this rook
        public override List<Vector2Int> GetLegalMoves(ChessPiece[,] board)
        {
            List<Vector2Int> legalMoves = new List<Vector2Int>();

            foreach (Vector2Int direction in rookDirections)
            {
                for (int distance = 1; distance < 8; distance++)
                {
                    int newRow = currentRow + (direction.x * distance);
                    int newCol = currentColumn + (direction.y * distance);

                    if (!IsValidPosition(newRow, newCol))
                        break; // Out of bounds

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

        // Highlights all legal moves when this rook is clicked
        private void OnMouseDown()
        {
            // Clear previous highlights
            ChessBoardPlacementHandler.Instance.ClearHighlights();

            // Get the current board state from the manager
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

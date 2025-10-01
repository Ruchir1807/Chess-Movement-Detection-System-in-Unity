using System.Collections.Generic;
using UnityEngine;

namespace ChessGame
{
    public class Pawn : ChessPiece
    {
        private void Awake()
        {
            pieceType = PieceType.Pawn;
        }

        public override List<Vector2Int> GetLegalMoves(ChessPiece[,] board)
        {
            List<Vector2Int> legalMoves = new List<Vector2Int>();
            int direction = (pieceColor == PieceColor.White) ? -1 : 1;
            int startingRow = (pieceColor == PieceColor.White) ? 6 : 1;

            int oneSquareForward = currentRow + direction;
            if (IsValidPosition(oneSquareForward, currentColumn) && IsSquareEmpty(board, oneSquareForward, currentColumn))
            {
                legalMoves.Add(new Vector2Int(oneSquareForward, currentColumn));
                // Only allow two squares forward if pawn has not moved yet and is on starting row
                if (!hasMoved && currentRow == startingRow)
                {
                    int twoSquaresForward = currentRow + (2 * direction);
                    if (IsValidPosition(twoSquaresForward, currentColumn) && IsSquareEmpty(board, twoSquaresForward, currentColumn))
                    {
                        legalMoves.Add(new Vector2Int(twoSquaresForward, currentColumn));
                    }
                }
            }
            // Diagonal captures
            int captureRow = currentRow + direction;
            int leftCaptureCol = currentColumn - 1;
            if (IsValidPosition(captureRow, leftCaptureCol) && IsEnemyPiece(board, captureRow, leftCaptureCol))
            {
                legalMoves.Add(new Vector2Int(captureRow, leftCaptureCol));
            }
            int rightCaptureCol = currentColumn + 1;
            if (IsValidPosition(captureRow, rightCaptureCol) && IsEnemyPiece(board, captureRow, rightCaptureCol))
            {
                legalMoves.Add(new Vector2Int(captureRow, rightCaptureCol));
            }
            return legalMoves;
        }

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

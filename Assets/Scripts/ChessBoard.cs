using System.Collections.Generic;
using UnityEngine;

namespace ChessGame
{
    public class ChessBoard : MonoBehaviour
    {
        [Header("Game State")]
        public PieceColor currentPlayer = PieceColor.White;
        public bool gameActive = true;

        [Header("Selection")]
        private ChessPiece selectedPiece = null;
        private List<Vector2Int> highlightedMoves = new List<Vector2Int>();

        // 8x8 board representation
        private ChessPiece[,] board = new ChessPiece[8, 8];

        private void Start()
        {
            InitializeBoard();
        }

        private void Update()
        {
            HandleInput();
        }

        private void InitializeBoard()
        {
            // Clear the board state
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    board[row, col] = null;
                }
            }
            // Do NOT instantiate or place pieces here.
            // Place all pieces manually in the Unity Editor.
        }

        public void RegisterPiece(ChessPiece piece, int row, int col)
        {
            if (IsValidPosition(row, col))
            {
                board[row, col] = piece;
            }
        }

        private void HandleInput()
        {
            if (!gameActive) return;

            if (Input.GetMouseButtonDown(0))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit))
                {
                    Vector2Int boardPos = GetBoardPosition(hit.point);
                    if (IsValidPosition(boardPos.x, boardPos.y))
                    {
                        HandleTileClick(boardPos.x, boardPos.y);
                    }
                }
            }
        }

        private Vector2Int GetBoardPosition(Vector3 worldPos)
        {
            int row = Mathf.RoundToInt(worldPos.z + 3.5f);
            int col = Mathf.RoundToInt(worldPos.x + 3.5f);
            return new Vector2Int(row, col);
        }

        private void HandleTileClick(int row, int col)
        {
            if (selectedPiece == null)
            {
                ChessPiece clickedPiece = board[row, col];
                if (clickedPiece != null && clickedPiece.pieceColor == currentPlayer)
                {
                    SelectPiece(clickedPiece);
                }
            }
            else
            {
                if (board[row, col] != null && board[row, col].pieceColor == currentPlayer)
                {
                    ClearSelection();
                    SelectPiece(board[row, col]);
                }
                else
                {
                    Vector2Int movePos = new Vector2Int(row, col);
                    if (highlightedMoves.Contains(movePos))
                    {
                        MovePiece(selectedPiece, row, col);
                    }
                    else
                    {
                        ClearSelection();
                    }
                }
            }
        }

        private void SelectPiece(ChessPiece piece)
        {
            selectedPiece = piece;
            HighlightLegalMoves(piece);
        }

        public void HighlightLegalMoves(ChessPiece piece)
        {
            ClearHighlights();
            List<Vector2Int> legalMoves = piece.GetLegalMoves(board);
            highlightedMoves = legalMoves;
            foreach (Vector2Int move in legalMoves)
            {
                bool isEnemyPiece = board[move.x, move.y] != null &&
                                   board[move.x, move.y].pieceColor != piece.pieceColor;
                ChessBoardPlacementHandler.Instance.Highlight(move.x, move.y);
                if (isEnemyPiece)
                {
                    HighlightEnemyPiece(move.x, move.y);
                }
            }
        }

        private void HighlightEnemyPiece(int row, int col)
        {
            Debug.Log($"Enemy piece at {row}, {col} can be captured!");
        }

        private void ClearSelection()
        {
            selectedPiece = null;
            ClearHighlights();
        }

        private void ClearHighlights()
        {
            ChessBoardPlacementHandler.Instance.ClearHighlights();
            highlightedMoves.Clear();
        }

        private void MovePiece(ChessPiece piece, int newRow, int newCol)
        {
            ChessPiece capturedPiece = board[newRow, newCol];
            if (capturedPiece != null)
            {
                Destroy(capturedPiece.gameObject);
            }
            board[piece.currentRow, piece.currentColumn] = null;
            board[newRow, newCol] = piece;
            piece.MoveTo(newRow, newCol);
            piece.transform.position = GetWorldPosition(newRow, newCol);
            currentPlayer = (currentPlayer == PieceColor.White) ? PieceColor.Black : PieceColor.White;
            ClearSelection();
            Debug.Log($"Moved {piece.pieceType} to {newRow}, {newCol}. Current player: {currentPlayer}");
        }

        private bool IsValidPosition(int row, int col)
        {
            return row >= 0 && row < 8 && col >= 0 && col < 8;
        }

        public ChessPiece GetPieceAt(int row, int col)
        {
            if (IsValidPosition(row, col))
            {
                return board[row, col];
            }
            return null;
        }

        public bool IsPositionUnderAttack(int row, int col, PieceColor attackingColor)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    ChessPiece piece = board[i, j];
                    if (piece != null && piece.pieceColor == attackingColor)
                    {
                        List<Vector2Int> moves = piece.GetLegalMoves(board);
                        foreach (Vector2Int move in moves)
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

        private Vector3 GetWorldPosition(int row, int col)
        {
            float x = col - 3.5f;
            float z = row - 3.5f;
            return new Vector3(x, 0, z);
        }
    }
}

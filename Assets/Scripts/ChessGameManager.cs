using UnityEngine;
using System.Collections.Generic;

namespace ChessGame
{
    public enum GameState
    {
        Playing,
        Check,
        Checkmate,
        Stalemate,
        Draw
    }

    public class ChessGameManager : MonoBehaviour
    {
        [Header("Game Components")]
        public ChessBoard chessBoard;
        public PieceFactory pieceFactory;
        public PieceSelector pieceSelector;

        [Header("Game State")]
        public GameState currentGameState = GameState.Playing;
        public PieceColor currentPlayer = PieceColor.White;

        private List<ChessPiece> allPieces = new List<ChessPiece>();
        private ChessPiece whiteKing;
        private ChessPiece blackKing;

        // Singleton pattern for easy access
        public static ChessGameManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            // Find necessary components if not assigned
            if (chessBoard == null)
                chessBoard = FindObjectOfType<ChessBoard>();

            if (pieceFactory == null)
                pieceFactory = FindObjectOfType<PieceFactory>();

            if (pieceSelector == null)
                pieceSelector = FindObjectOfType<PieceSelector>();

            // Instead of creating pieces, just refresh pieces from scene
            RefreshPieceList();

            // Initialize game state
            currentGameState = GameState.Playing;
            currentPlayer = PieceColor.White;

            Debug.Log("Chess game initialized. White to move.");
        }

        public void RefreshPieceList()
        {
            allPieces.Clear();
            ChessPiece[] pieces = FindObjectsOfType<ChessPiece>();

            foreach (ChessPiece piece in pieces)
            {
                allPieces.Add(piece);

                // Store king references
                if (piece.pieceType == PieceType.King)
                {
                    if (piece.pieceColor == PieceColor.White)
                        whiteKing = piece;
                    else
                        blackKing = piece;
                }
            }
        }

        public void OnPieceMoved(ChessPiece movedPiece, int fromRow, int fromCol, int toRow, int toCol)
        {
            Debug.Log($"{movedPiece.pieceColor} {movedPiece.pieceType} moved from ({fromRow},{fromCol}) to ({toRow},{toCol})");

            CheckGameState();

            if (currentGameState == GameState.Playing || currentGameState == GameState.Check)
            {
                SwitchPlayer();
            }
        }

        private void SwitchPlayer()
        {
            currentPlayer = (currentPlayer == PieceColor.White) ? PieceColor.Black : PieceColor.White;

            if (chessBoard != null)
            {
                chessBoard.currentPlayer = currentPlayer;
            }

            Debug.Log($"Current player: {currentPlayer}");
        }

        private void CheckGameState()
        {
            ChessPiece currentKing = (currentPlayer == PieceColor.White) ? whiteKing : blackKing;

            if (currentKing != null && IsKingInCheck(currentKing))
            {
                if (HasLegalMoves(currentPlayer))
                {
                    currentGameState = GameState.Check;
                    Debug.Log($"{currentPlayer} king is in check!");
                }
                else
                {
                    currentGameState = GameState.Checkmate;
                    Debug.Log($"Checkmate! {GetOppositeColor(currentPlayer)} wins!");
                }
            }
            else
            {
                if (!HasLegalMoves(currentPlayer))
                {
                    currentGameState = GameState.Stalemate;
                    Debug.Log("Stalemate! Game is a draw.");
                }
                else
                {
                    currentGameState = GameState.Playing;
                }
            }
        }

        private bool IsKingInCheck(ChessPiece king)
        {
            if (king == null || chessBoard == null) return false;
            return chessBoard.IsPositionUnderAttack(king.currentRow, king.currentColumn, GetOppositeColor(king.pieceColor));
        }

        private bool HasLegalMoves(PieceColor color)
        {
            foreach (ChessPiece piece in allPieces)
            {
                if (piece.pieceColor == color)
                {
                    List<Vector2Int> moves = piece.GetLegalMoves(GetCurrentBoardState());
                    if (moves.Count > 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public ChessPiece[,] GetCurrentBoardState()
        {
            ChessPiece[,] board = new ChessPiece[8, 8];

            foreach (ChessPiece piece in allPieces)
            {
                if (piece != null)
                {
                    board[piece.currentRow, piece.currentColumn] = piece;
                }
            }

            return board;
        }

        private PieceColor GetOppositeColor(PieceColor color)
        {
            return (color == PieceColor.White) ? PieceColor.Black : PieceColor.White;
        }

        public List<ChessPiece> GetPiecesByColor(PieceColor color)
        {
            List<ChessPiece> pieces = new List<ChessPiece>();

            foreach (ChessPiece piece in allPieces)
            {
                if (piece != null && piece.pieceColor == color)
                {
                    pieces.Add(piece);
                }
            }

            return pieces;
        }

        public bool IsPlayerTurn(PieceColor color)
        {
            return currentPlayer == color && (currentGameState == GameState.Playing || currentGameState == GameState.Check);
        }
    }
}

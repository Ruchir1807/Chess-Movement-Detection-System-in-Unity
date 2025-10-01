using UnityEngine;
using System.Collections.Generic;

namespace ChessGame
{
    [System.Serializable]
    public class PiecePrefabs
    {
        [Header("White Pieces")]
        public GameObject whitePawn;
        public GameObject whiteRook;
        public GameObject whiteKnight;
        public GameObject whiteBishop;
        public GameObject whiteQueen;
        public GameObject whiteKing;

        [Header("Black Pieces")]
        public GameObject blackPawn;
        public GameObject blackRook;
        public GameObject blackKnight;
        public GameObject blackBishop;
        public GameObject blackQueen;
        public GameObject blackKing;
    }

    public class PieceFactory : MonoBehaviour
    {
        [SerializeField] private PiecePrefabs piecePrefabs;

        private Dictionary<PieceType, GameObject> whitePieces;
        private Dictionary<PieceType, GameObject> blackPieces;

        private void Awake()
        {
            InitializePieceDictionaries();
        }

        private void InitializePieceDictionaries()
        {
            whitePieces = new Dictionary<PieceType, GameObject>
            {
                { PieceType.Pawn, piecePrefabs.whitePawn },
                { PieceType.Rook, piecePrefabs.whiteRook },
                { PieceType.Knight, piecePrefabs.whiteKnight },
                { PieceType.Bishop, piecePrefabs.whiteBishop },
                { PieceType.Queen, piecePrefabs.whiteQueen },
                { PieceType.King, piecePrefabs.whiteKing }
            };

            blackPieces = new Dictionary<PieceType, GameObject>
            {
                { PieceType.Pawn, piecePrefabs.blackPawn },
                { PieceType.Rook, piecePrefabs.blackRook },
                { PieceType.Knight, piecePrefabs.blackKnight },
                { PieceType.Bishop, piecePrefabs.blackBishop },
                { PieceType.Queen, piecePrefabs.blackQueen },
                { PieceType.King, piecePrefabs.blackKing }
            };
        }

        // No instantiation or piece creation methods included.
        // All piece placement and testing should be done manually in the Unity Editor.
    }
}

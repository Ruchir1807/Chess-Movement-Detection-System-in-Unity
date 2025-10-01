using UnityEngine;

namespace ChessGame
{
    public class PieceSelector : MonoBehaviour
    {
        private ChessBoard chessBoard;
        private Camera mainCamera;

        private void Start()
        {
            chessBoard = FindObjectOfType<ChessBoard>();
            mainCamera = Camera.main;
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                HandleMouseClick();
            }
        }

        private void HandleMouseClick()
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                // Check if we hit a chess piece
                ChessPiece piece = hit.collider.GetComponent<ChessPiece>();
                if (piece != null)
                {
                    piece.OnPieceSelected(); // Only highlight moves, no movement or instantiation
                    return;
                }

                // Optionally, handle board tile clicks if needed for highlighting
                // (No instantiation or movement logic here)
            }
        }

        private Vector2Int GetBoardPositionFromHit(RaycastHit hit)
        {
            // Convert hit point to board coordinates
            Vector3 localPos = hit.point;
            int row = Mathf.FloorToInt(localPos.z + 4);
            int col = Mathf.FloorToInt(localPos.x + 4);
            row = Mathf.Clamp(row, 0, 7);
            col = Mathf.Clamp(col, 0, 7);
            return new Vector2Int(row, col);
        }
    }
}

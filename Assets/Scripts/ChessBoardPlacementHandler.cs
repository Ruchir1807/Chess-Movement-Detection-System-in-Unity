using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
public sealed class ChessBoardPlacementHandler : MonoBehaviour
{
    [SerializeField] private GameObject[] _rowsArray;
    [SerializeField] private GameObject _highlightPrefab; // Yellow (normal move)
    [SerializeField] private GameObject _attackHighlightPrefab; // Red (capture move)
    private GameObject[,] _chessBoard;

    internal static ChessBoardPlacementHandler Instance;

    private void Awake()
    {
        Instance = this;
        GenerateArray();
    }

    private void GenerateArray()
    {
        _chessBoard = new GameObject[8, 8];
        for (var i = 0; i < 8; i++)
        {
            for (var j = 0; j < 8; j++)
            {
                // If your columns are reversed, use (7 - j) instead of j
                _chessBoard[i, j] = _rowsArray[i].transform.GetChild(j).gameObject;
            }
        }
    }

    internal GameObject GetTile(int i, int j)
    {
        try
        {
            return _chessBoard[i, j];
        }
        catch (Exception)
        {
            Debug.LogError("Invalid row or column.");
            return null;
        }
    }

    // Highlight with color based on isCapture
    internal void Highlight(int row, int col, bool isCapture = false)
    {
        var tile = GetTile(row, col)?.transform;
        if (tile == null)
        {
            Debug.LogError("Invalid row or column.");
            return;
        }
        var prefab = isCapture ? _attackHighlightPrefab : _highlightPrefab;
        Instantiate(prefab, tile.transform.position, Quaternion.identity, tile.transform);
    }

    internal void ClearHighlights()
    {
        for (var i = 0; i < 8; i++)
        {
            for (var j = 0; j < 8; j++)
            {
                var tile = GetTile(i, j);
                if (tile.transform.childCount <= 0) continue;
                var toDestroy = new List<GameObject>();
                foreach (Transform childTransform in tile.transform)
                {
                    if (childTransform.gameObject.CompareTag("Highlight"))
                    {
                        toDestroy.Add(childTransform.gameObject);
                    }
                }
                foreach (var obj in toDestroy)
                {
                    Destroy(obj);
                }
            }
        }
    }
}

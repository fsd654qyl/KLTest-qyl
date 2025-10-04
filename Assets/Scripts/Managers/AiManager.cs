using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Managers
{
    public class AiManager : MonoBehaviour
    {
        private static int BoardSize => GlobalConst.BoardSize;
        private static int[,] WinConditions => GlobalConst.WinConditions;
        [HideInInspector] public AiDifficulty difficulty = AiDifficulty.Medium;
        [HideInInspector] public CellStatus aiRole = CellStatus.X;

        public int GetAiMove(CellStatus[] board)
        {
            return Random.value <= GetBestMoveProbability() ? GetBestMove(board) : GetRandomMove(board);
        }

        float GetBestMoveProbability()
        {
            if (difficulty == AiDifficulty.Hard)
                return 0.9f;
            if (difficulty == AiDifficulty.Easy)
                return 0.1f;
            return 0.5f;
        }

        int GetRandomMove(CellStatus[] board)
        {
            List<int> emptyCells = new List<int>();
            for (var i = 0; i < BoardSize; i++)
            {
                if (board[i] == CellStatus.None)
                {
                    emptyCells.Add(i);
                }
            }

            var chosen = emptyCells[Random.Range(0, emptyCells.Count)];
            Debug.Log($"ai choose {chosen} randomly");
            return chosen;
        }

        int GetBestMove(CellStatus[] board)
        {
            for (int i = 0; i < BoardSize; i++)
            {
                if (board[i] != CellStatus.None) continue;

                if (CheckWin(board, aiRole, i))
                {
                    Debug.Log($"ai choose {i} because it leads to win");
                    return i;
                }
            }

            var humanRole = aiRole == CellStatus.X ? CellStatus.O : CellStatus.X;
            for (int i = 0; i < BoardSize; i++)
            {
                if (board[i] != CellStatus.None) continue;
                if (CheckWin(board, humanRole, i))
                {
                    Debug.Log($"ai choose {i} because it prevents lose");
                    return i;
                }
            }

            if (board[GlobalConst.Center] == CellStatus.None)
            {
                Debug.Log($"ai choose {GlobalConst.Center} because it is center");
                return GlobalConst.Center;
            }

            List<int> availableCorners = new List<int>();
            foreach (var corner in GlobalConst.Corners)
            {
                if (board[corner] == CellStatus.None)
                    availableCorners.Add(corner);
            }

            if (availableCorners.Count > 0)
            {
                var chosenCorner = availableCorners[Random.Range(0, availableCorners.Count)];
                Debug.Log($"ai choose {chosenCorner} because it is corner");
                return chosenCorner;
            }

            return GetRandomMove(board);
        }

        bool CheckWin(CellStatus[] board, CellStatus tryPlayer, int tryIndex)
        {
            board[tryIndex] = tryPlayer;
            for (var i = 0; i < WinConditions.GetLength(0); i++)
            {
                var a = WinConditions[i, 0];
                var b = WinConditions[i, 1];
                var c = WinConditions[i, 2];

                if (board[a] == tryPlayer && board[a] == board[b] && board[b] == board[c])
                {
                    board[tryIndex] = CellStatus.None;
                    return true;
                }
            }

            board[tryIndex] = CellStatus.None;
            return false;
        }
    }
}
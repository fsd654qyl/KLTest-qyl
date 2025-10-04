using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Managers
{
    public class GameplayManager : MonoBehaviour
    {
        private static int BoardSize => GlobalConst.BoardSize;
        private static int[,] WinConditions => GlobalConst.WinConditions;

        [SerializeField] private Button[] buttons;
        [SerializeField] private Text statusText;
        [SerializeField] private GameObject newGamePanel;

        private readonly CellStatus[] _board = new CellStatus[BoardSize];
        private CellStatus _curPlayer;
        private GameState _gameState;
        [HideInInspector] public GameMode gameMode = GameMode.MediumAi;
        private AiManager _ai;

        private void Start()
        {
            _ai = GetComponent<AiManager>();

            for (var i = 0; i < BoardSize; i++)
            {
                var index = i;
                buttons[i].onClick.AddListener(() => OnCellClick(index));
            }
        }

        public void InitializeGame()
        {
            for (var i = 0; i < BoardSize; i++)
            {
                _board[i] = CellStatus.None;
                buttons[i].GetComponentInChildren<Text>().text = "";
                buttons[i].interactable = true;
                buttons[i].image.color = Color.white;
            }

            _curPlayer = CellStatus.O;
            _gameState = GameState.Playing;
            UpdateStatusUI();
            if (gameMode != GameMode.Pvp && _curPlayer == _ai.aiRole)
            {
                StartCoroutine(AiMove());
            }
        }

        void OnCellClick(int index)
        {
            if (_gameState != GameState.Playing || _board[index] != CellStatus.None)
                return;
            if (gameMode != GameMode.Pvp && _curPlayer == _ai.aiRole)
                return;
            MakeMove(index);
            CheckGameState();
            if (gameMode != GameMode.Pvp && _gameState == GameState.Playing)
            {
                StartCoroutine(AiMove());
            }
        }

        void MakeMove(int index)
        {
            _board[index] = _curPlayer;
            buttons[index].GetComponentInChildren<Text>().text = _curPlayer.ToString();
            buttons[index].interactable = false;
        }

        void CheckGameState()
        {
            if (CheckWin())
            {
                UpdateStatusUI();
                return;
            }

            if (CheckDraw())
            {
                UpdateStatusUI();
                return;
            }

            _curPlayer = (_curPlayer == CellStatus.O) ? CellStatus.X : CellStatus.O;
            UpdateStatusUI();
        }

        IEnumerator AiMove()
        {
            statusText.text = "Ai思考中.";
            yield return new WaitForSeconds(0.2f);
            statusText.text = "Ai思考中..";
            yield return new WaitForSeconds(0.2f);
            statusText.text = "Ai思考中...";
            yield return new WaitForSeconds(0.2f);
            int move = _ai.GetAiMove(_board);
            MakeMove(move);
            CheckGameState();
        }

        bool CheckWin()
        {
            for (var i = 0; i < WinConditions.GetLength(0); i++)
            {
                var a = WinConditions[i, 0];
                var b = WinConditions[i, 1];
                var c = WinConditions[i, 2];

                if (_board[a] != CellStatus.None && _board[a] == _board[b] && _board[b] == _board[c])
                {
                    _gameState = _board[a] == CellStatus.O ? GameState.OWin : GameState.XWin;
                    HighlightWinCells(a, b, c);
                    return true;
                }
            }

            return false;
        }

        bool CheckDraw()
        {
            for (var i = 0; i < BoardSize; i++)
            {
                if (_board[i] == CellStatus.None)
                {
                    return false;
                }
            }

            _gameState = GameState.Draw;
            return true;
        }

        void UpdateStatusUI()
        {
            switch (_gameState)
            {
                case GameState.Playing:
                    statusText.text = $"当前玩家：{_curPlayer}";
                    break;
                case GameState.XWin:
                    statusText.text = "X 获胜！";
                    break;
                case GameState.OWin:
                    statusText.text = "O 获胜！";
                    break;
                case GameState.Draw:
                    statusText.text = "平局!";
                    break;
            }

            newGamePanel.SetActive(_gameState != GameState.Playing);
        }

        void HighlightWinCells(int a, int b, int c)
        {
            buttons[a].image.color = Color.yellow;
            buttons[b].image.color = Color.yellow;
            buttons[c].image.color = Color.yellow;
        }
    }
}
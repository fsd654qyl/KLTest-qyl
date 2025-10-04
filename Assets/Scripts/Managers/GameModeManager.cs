using UnityEngine;
using UnityEngine.UI;

namespace Managers
{
    public class GameModeManager : MonoBehaviour
    {
        [SerializeField] private Toggle[] modeToggles;
        [SerializeField] private Text modeText;
        [SerializeField] private Toggle[] firstHandToggles;

        private GameplayManager _gameplayManager;
        private AiManager _ai;

        private void Start()
        {
            _gameplayManager = GetComponent<GameplayManager>();
            _ai = GetComponent<AiManager>();

            for (var i = 0; i < 4; i++)
            {
                var index = i;
                modeToggles[i].onValueChanged.AddListener((isOn) =>
                {
                    if (isOn) SetGameMode(index);
                });
            }
            
            firstHandToggles[0].onValueChanged.AddListener((isOn) =>
            {
                if (isOn) _ai.aiRole = CellStatus.X;
            });
            firstHandToggles[1].onValueChanged.AddListener((isOn) =>
            {
                if (isOn) _ai.aiRole = CellStatus.O;
            });

            modeToggles[(int)GameMode.MediumAi].isOn = true;
            SetGameMode((int)GameMode.MediumAi);
            _ai.aiRole = CellStatus.X;
        }

        void SetGameMode(int mode)
        {
            switch (mode)
            {
                case (int)GameMode.Pvp:
                    _gameplayManager.gameMode = GameMode.Pvp;
                    modeText.text = "当前模式：玩家对战";
                    break;
                case (int)GameMode.EasyAi:
                    _gameplayManager.gameMode = GameMode.EasyAi;
                    _ai.difficulty = AiDifficulty.Easy;
                    modeText.text = "当前模式：简单人机";
                    break;
                case (int)GameMode.MediumAi:
                    _gameplayManager.gameMode = GameMode.MediumAi;
                    _ai.difficulty = AiDifficulty.Medium;
                    modeText.text = "当前模式：中等人机";
                    break;
                case (int)GameMode.HardAi:
                    _gameplayManager.gameMode = GameMode.HardAi;
                    _ai.difficulty = AiDifficulty.Hard;
                    modeText.text = "当前模式：困难人机";
                    break;
            }

            foreach (var toggle in firstHandToggles)
            {
                toggle.gameObject.SetActive(mode != (int)GameMode.Pvp);
            }
        }
    }
}
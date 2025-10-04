using UnityEditor;
using UnityEngine;

namespace Managers
{
    public class GameProgressManager : MonoBehaviour
    {
        public void EndGame()
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Shooter
{
    /// <summary>
    /// Simple scene navigation helpers for world-space UI buttons.
    /// </summary>
    public class SceneNav : MonoBehaviour
    {
        public void LoadScene(string sceneName) => SceneManager.LoadScene(sceneName);

        public void ReloadScene() =>
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        public void Quit()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}

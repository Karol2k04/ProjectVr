using TMPro;
using UnityEngine;

namespace Shooter
{
    /// <summary>
    /// Tracks the player's score for the shooting range and pushes it to a
    /// world-space TMP label.
    /// </summary>
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }

        public TMP_Text scoreText;
        public string format = "SCORE: {0}";

        int _score;

        void Awake()
        {
            Instance = this;
            UpdateText();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void AddScore(int amount)
        {
            _score += amount;
            UpdateText();
        }

        public void ResetScore()
        {
            _score = 0;
            UpdateText();
        }

        void UpdateText()
        {
            if (scoreText != null) scoreText.text = string.Format(format, _score);
        }
    }
}

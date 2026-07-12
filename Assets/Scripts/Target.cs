using UnityEngine;

namespace Shooter
{
    /// <summary>
    /// A shootable target. When hit it awards points, plays feedback, hides
    /// itself, then respawns after a delay so the range keeps going.
    /// </summary>
    public class Target : MonoBehaviour
    {
        [Header("Scoring")]
        public int points = 10;
        public float respawnDelay = 2.5f;

        [Header("Feedback")]
        public GameObject hitEffect;
        public AudioClip hitClip;

        bool _down;

        public void Hit(Vector3 point, float damage)
        {
            if (_down) return;
            _down = true;

            if (ScoreManager.Instance != null) ScoreManager.Instance.AddScore(points);
            if (hitEffect != null) Instantiate(hitEffect, point, Quaternion.identity);
            if (hitClip != null) AudioSource.PlayClipAtPoint(hitClip, point);

            SetActiveState(false);
            if (respawnDelay > 0f) Invoke(nameof(Respawn), respawnDelay);
        }

        void Respawn()
        {
            _down = false;
            SetActiveState(true);
        }

        void SetActiveState(bool visible)
        {
            foreach (var r in GetComponentsInChildren<Renderer>(true)) r.enabled = visible;
            foreach (var c in GetComponentsInChildren<Collider>(true)) c.enabled = visible;
        }
    }
}

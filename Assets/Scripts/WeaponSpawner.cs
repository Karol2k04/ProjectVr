using UnityEngine;

namespace Shooter
{
    /// <summary>
    /// Spawns the weapon chosen in the main menu at a spawn point in the
    /// shooting range, ready for the player to grab.
    /// </summary>
    public class WeaponSpawner : MonoBehaviour
    {
        public WeaponDatabase database;
        public Transform spawnPoint;

        void Start()
        {
            if (database == null || database.Count == 0) return;
            var entry = database.Get(GameState.SelectedWeaponIndex);
            if (entry == null || entry.prefab == null) return;

            Transform p = spawnPoint != null ? spawnPoint : transform;
            Instantiate(entry.prefab, p.position, p.rotation);
        }
    }
}

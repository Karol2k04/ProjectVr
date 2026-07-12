using System;
using UnityEngine;

namespace Shooter
{
    /// <summary>
    /// Shared list of selectable weapons. Referenced by both the main menu
    /// (to preview / choose) and the shooting range (to spawn the chosen one).
    /// </summary>
    [CreateAssetMenu(fileName = "WeaponDatabase", menuName = "Shooter/Weapon Database")]
    public class WeaponDatabase : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            public string displayName;
            public GameObject prefab;
        }

        public Entry[] weapons;

        public int Count => weapons != null ? weapons.Length : 0;

        public Entry Get(int index)
        {
            if (weapons == null || weapons.Length == 0) return null;
            index = Mathf.Clamp(index, 0, weapons.Length - 1);
            return weapons[index];
        }
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Shooter
{
    /// <summary>
    /// Spawns the weapon chosen in the main menu at a spawn point in the
    /// shooting range. By default it also auto-equips the weapon into the
    /// player's (right) hand so the game is immediately playable without having
    /// to manually grab a small object - while still leaving it as a normal
    /// grab interactable that can be dropped and re-grabbed on a headset.
    /// </summary>
    public class WeaponSpawner : MonoBehaviour
    {
        public WeaponDatabase database;
        public Transform spawnPoint;

        [Tooltip("Place the spawned weapon directly into the player's hand on start.")]
        public bool autoEquip = true;

        [Tooltip("Prefer the interactor whose hierarchy contains this word (e.g. Right).")]
        public string preferredHandKeyword = "Right";

        void Start()
        {
            if (database == null || database.Count == 0) return;
            var entry = database.Get(GameState.SelectedWeaponIndex);
            if (entry == null || entry.prefab == null) return;

            Transform p = spawnPoint != null ? spawnPoint : transform;
            var gun = Instantiate(entry.prefab, p.position, p.rotation);

            if (autoEquip)
                StartCoroutine(EquipNextFrame(gun));
        }

        // Wait a frame so the XR interactors are registered, then force-select
        // the weapon into a hand.
        IEnumerator EquipNextFrame(GameObject gun)
        {
            yield return null;

            var grab = gun.GetComponentInChildren<XRGrabInteractable>();
            if (grab == null) yield break;

            var manager = grab.interactionManager;
            if (manager == null) manager = FindAnyObjectByType<XRInteractionManager>();
            if (manager == null) yield break;

            var interactor = FindHandInteractor();
            if (interactor is IXRSelectInteractor selectInteractor)
                manager.SelectEnter(selectInteractor, (IXRSelectInteractable)grab);
        }

        // Find a select-capable interactor, preferring the right hand.
        IXRSelectInteractor FindHandInteractor()
        {
            var interactors = FindObjectsByType<NearFarInteractor>(FindObjectsSortMode.None);
            IXRSelectInteractor fallback = null;

            foreach (var nf in interactors)
            {
                fallback = nf;
                if (PathContains(nf.transform, preferredHandKeyword))
                    return nf;
            }
            return fallback;
        }

        static bool PathContains(Transform t, string keyword)
        {
            if (string.IsNullOrEmpty(keyword)) return false;
            keyword = keyword.ToLowerInvariant();
            for (var cur = t; cur != null; cur = cur.parent)
            {
                if (cur.name.ToLowerInvariant().Contains(keyword))
                    return true;
            }
            return false;
        }
    }
}

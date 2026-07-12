using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Shooter
{
    /// <summary>
    /// Drives the main menu: spins through the weapon database showing a live
    /// 3D preview, and loads the shooting range with the chosen weapon.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        public WeaponDatabase database;
        public Transform previewAnchor;
        public TMP_Text weaponNameText;
        public string gameSceneName = "ShootingRange";

        [Header("Preview")]
        public float previewScale = 0.18f;
        public float spinSpeed = 35f;

        int _index;
        GameObject _preview;

        void Start()
        {
            _index = GameState.SelectedWeaponIndex;
            ShowPreview();
        }

        void Update()
        {
            if (_preview != null)
                _preview.transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
        }

        public void Next()
        {
            if (database == null || database.Count == 0) return;
            _index = (_index + 1) % database.Count;
            ShowPreview();
        }

        public void Previous()
        {
            if (database == null || database.Count == 0) return;
            _index = (_index - 1 + database.Count) % database.Count;
            ShowPreview();
        }

        public void Play()
        {
            GameState.SelectedWeaponIndex = _index;
            SceneManager.LoadScene(gameSceneName);
        }

        void ShowPreview()
        {
            if (_preview != null) Destroy(_preview);
            if (database == null || database.Count == 0) return;

            var entry = database.Get(_index);
            if (weaponNameText != null) weaponNameText.text = entry.displayName;
            if (entry.prefab == null || previewAnchor == null) return;

            _preview = Instantiate(entry.prefab, previewAnchor);
            _preview.transform.localPosition = Vector3.zero;
            _preview.transform.localRotation = Quaternion.identity;
            _preview.transform.localScale = Vector3.one * previewScale;
            StripForPreview(_preview);
        }

        // Turn a grabbable gun prefab into an inert display model. We disable
        // (rather than destroy) components to avoid RequireComponent dependency
        // warnings, and make the body kinematic so it floats instead of falling.
        static void StripForPreview(GameObject go)
        {
            foreach (var gun in go.GetComponentsInChildren<GunController>(true)) gun.enabled = false;
            foreach (var grab in go.GetComponentsInChildren<XRGrabInteractable>(true)) grab.enabled = false;
            foreach (var rb in go.GetComponentsInChildren<Rigidbody>(true))
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }
            foreach (var col in go.GetComponentsInChildren<Collider>(true)) col.enabled = false;
        }
    }
}

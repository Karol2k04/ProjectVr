using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Shooter
{
    /// <summary>
    /// Hitscan gun. While the gun is held, pressing the controller's activate
    /// (trigger) input fires a raycast from the muzzle. Anything with a
    /// <see cref="Target"/> in its parent chain gets scored.
    /// </summary>
    [RequireComponent(typeof(XRGrabInteractable))]
    public class GunController : MonoBehaviour
    {
        [Header("Firing")]
        public Transform muzzle;
        public float range = 80f;
        public float damage = 1f;
        public LayerMask hitMask = ~0;

        [Header("Feedback")]
        public AudioClip fireClip;
        public ParticleSystem muzzleFlash;
        public LineRenderer tracer;
        public float tracerDuration = 0.04f;

        XRGrabInteractable _grab;
        AudioSource _audio;

        void Awake()
        {
            _grab = GetComponent<XRGrabInteractable>();
            _audio = GetComponent<AudioSource>();
            if (tracer != null) tracer.enabled = false;
        }

        void OnEnable()
        {
            if (_grab != null) _grab.activated.AddListener(OnActivated);
        }

        void OnDisable()
        {
            if (_grab != null) _grab.activated.RemoveListener(OnActivated);
        }

        void OnActivated(ActivateEventArgs args) => Fire();

        public void Fire()
        {
            Transform m = muzzle != null ? muzzle : transform;
            Vector3 origin = m.position;
            Vector3 dir = m.forward;

            if (muzzleFlash != null) muzzleFlash.Play();
            if (_audio != null && fireClip != null) _audio.PlayOneShot(fireClip);

            Vector3 endPoint = origin + dir * range;
            if (Physics.Raycast(origin, dir, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                endPoint = hit.point;
                var target = hit.collider.GetComponentInParent<Target>();
                if (target != null) target.Hit(hit.point, damage);
            }

            if (tracer != null) StartCoroutine(ShowTracer(origin, endPoint));
        }

        IEnumerator ShowTracer(Vector3 a, Vector3 b)
        {
            tracer.positionCount = 2;
            tracer.SetPosition(0, a);
            tracer.SetPosition(1, b);
            tracer.enabled = true;
            yield return new WaitForSeconds(tracerDuration);
            if (tracer != null) tracer.enabled = false;
        }
    }
}

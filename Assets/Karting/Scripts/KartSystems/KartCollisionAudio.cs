using UnityEngine;
using FMODUnity;

namespace KartGame.KartSystems
{
    /// <summary>
    /// Plays an FMOD one-shot when the kart physically collides with something
    /// hard enough (e.g. a wall). Attach this to the kart's root object — the one
    /// that has the Rigidbody (the ArcadeKart) — and assign a collision event in
    /// the Inspector (e.g. event:/Sfx/Collision/CollisionWalls).
    ///
    /// This is the FMOD equivalent of Unity's AudioSource one-shot: RuntimeManager
    /// .PlayOneShot creates, starts, 3D-positions and auto-releases the event for us.
    /// </summary>
    public class KartCollisionAudio : MonoBehaviour
    {
        [Tooltip("FMOD event to play on a hard collision, e.g. event:/Sfx/Collision/CollisionWalls")]
        public EventReference CollisionEvent;

        [Tooltip("Minimum impact speed required to play the sound. Filters out gentle scrapes.")]
        public float MinImpactSpeed = 3f;

        [Tooltip("Log every collision to the Console (helpful while wiring this up).")]
        public bool DebugLog = true;

        void OnCollisionEnter(Collision collision)
        {
            float impact = collision.relativeVelocity.magnitude;

            if (DebugLog)
                Debug.Log($"[KartCollisionAudio] Hit '{collision.gameObject.name}' @ impact {impact:F1} (threshold {MinImpactSpeed})");

            if (CollisionEvent.IsNull) return;
            if (impact < MinImpactSpeed) return;

            RuntimeManager.PlayOneShot(CollisionEvent, collision.GetContact(0).point);
        }
    }
}

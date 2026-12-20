// The player's fixed seat in the kiosk: puts the player here at the start (from then on they only swivel) and draws the
// reach in the Scene view so designers can check that everything is within range.
using Hafaka.Core;
using UnityEngine;

namespace Hafaka.Player
{
    [DefaultExecutionOrder(-50)] // NOTE: Before PlayerLook.Awake, which levels the view from the player's starting yaw.
    public class PlayerSeat : MonoBehaviour
    {
        private const float DefaultEyeHeight = 1.6f;
        private const float FallbackReach = 2.5f;

        [Tooltip("The Player object (root). Moved here, facing this object's blue arrow, when the game starts.")]
        [SerializeField] private Transform player;

        private void Awake()
        {
            if (!player)
            {
                Debug.LogError("[PlayerSeat] Player is not assigned – the player stays where it was placed.", this);
                return;
            }
            // NOTE: Yaw only – the view always starts level.
            player.SetPositionAndRotation(transform.position, Quaternion.Euler(0f, transform.eulerAngles.y, 0f));
        }

        // NOTE: Scene view, when selected: the reach sphere (GameConfig → Interaction → Range) around the player's eyes.
        private void OnDrawGizmosSelected()
        {
            Vector3 eyes = transform.position + Vector3.up * EyeHeight();
            Gizmos.color = new Color(0.2f, 0.9f, 1f, 0.8f);
            Gizmos.DrawWireSphere(eyes, ReachRange());
            Gizmos.DrawLine(transform.position, eyes);
            Gizmos.DrawRay(eyes, Quaternion.Euler(0f, transform.eulerAngles.y, 0f) * Vector3.forward * 0.5f);
        }

        // NOTE: Camera height above the player's pivot – so the sphere matches where the interaction ray starts.
        private float EyeHeight()
        {
            Camera eyes = player ? player.GetComponentInChildren<Camera>() : null;
            return eyes ? eyes.transform.position.y - player.position.y : DefaultEyeHeight;
        }

        // NOTE: Play Mode reads the live config; in the editor it reads the GameConfig in the open scene.
        private static float ReachRange()
        {
            if (GameConfig.Instance)
                return GameConfig.Instance.InteractionSettings.Range;
            GameConfig config = FindAnyObjectByType<GameConfig>();
            return config ? config.InteractionSettings.Range : FallbackReach;
        }
    }
}
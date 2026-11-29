// Pause menu: Resume and Quit. Opened by ESC through PauseController, which already stops time and frees the cursor.
using Hafaka.Core;
using Hafaka.Systems;
using UnityEngine;

namespace Hafaka.UI.Screens
{
    public class PauseMenuScreen : UIScreen
    {
        [SerializeField] private PauseController pause;

        // NOTE: PauseController registers the pause with ScreenStateTracker itself – registering here would count it twice.
        protected override bool StopsGameplay => false;

        private void Awake()
        {
            if (!pause)
                Debug.LogError("[PauseMenuScreen] Pause (PauseController) is not assigned.", this);
        }

        protected override void BindScreen()
        {
            BindButton("resume-button", HandleResume);
            BindButton("quit-button", HandleQuit);
        }

        protected override void Subscribe(GameEventsRelay relay) => relay.OnPauseChanged.AddListener(HandlePauseChanged);
        protected override void Unsubscribe(GameEventsRelay relay) => relay.OnPauseChanged.RemoveListener(HandlePauseChanged);

        private void HandlePauseChanged(bool isPaused)
        {
            if (isPaused)
                Open();
            else
                Close();
        }

        private void HandleResume() => pause.SetPaused(false);

        // NOTE: Stops Play Mode in the editor, quits in a build.
        private static void HandleQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
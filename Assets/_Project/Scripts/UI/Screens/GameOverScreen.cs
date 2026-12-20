// Game over: the suspicion meter filled up and the inspector arrived. Restart reloads the scene; Quit leaves the game.
using Hafaka.Core;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

namespace Hafaka.UI.Screens
{
    public class GameOverScreen : UIScreen
    {
        private Label _summaryLabel;
        private int _day; // NOTE: Last work day started – shown in the summary.

        protected override void BindScreen()
        {
            _summaryLabel = Find<Label>("summary-label");
            BindButton("restart-button", HandleRestart);
            BindButton("quit-button", HandleQuit);
        }

        protected override void Subscribe(GameEventsRelay relay)
        {
            relay.OnGameOver.AddListener(HandleGameOver);
            relay.OnWorkDayStarted.AddListener(HandleWorkDayStarted);
        }

        protected override void Unsubscribe(GameEventsRelay relay)
        {
            relay.OnGameOver.RemoveListener(HandleGameOver);
            relay.OnWorkDayStarted.RemoveListener(HandleWorkDayStarted);
        }

        protected override void OnBound()
        {
            base.OnBound();
            Redraw();
        }

        private void HandleWorkDayStarted(int day) => _day = day;

        // NOTE: Stays open for good – time, the player and customer patience stay stopped.
        private void HandleGameOver()
        {
            Redraw();
            Open();
        }

        private void Redraw() =>
            _summaryLabel.text = _day > 0
                ? $"Too many bad reviews. The inspector shut you down on day {_day}."
                : "Too many bad reviews.";

        // NOTE: The scene must be in the Build Profile's scene list, or Unity can't reload it.
        private void HandleRestart()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (scene.buildIndex < 0)
            {
                Debug.LogError("[GameOverScreen] Add this scene to File → Build Profiles → Scene List so Restart can reload it.", this);
                return;
            }
            SceneManager.LoadScene(scene.buildIndex);
        }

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
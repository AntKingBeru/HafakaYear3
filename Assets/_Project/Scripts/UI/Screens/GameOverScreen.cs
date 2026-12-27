// The end of the game: the inspector shut the kiosk down, or every shift was completed. Restart reloads the scene.
using Hafaka.Core;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

namespace Hafaka.UI.Screens
{
    public class GameOverScreen : UIScreen
    {
        private Label _titleLabel;
        private Label _summaryLabel;
        private int _day; // NOTE: Last work day started.
        private bool _isVictory;

        protected override void BindScreen()
        {
            _titleLabel = Find<Label>("title-label");
            _summaryLabel = Find<Label>("summary-label");
            BindButton("restart-button", HandleRestart);
            BindButton("quit-button", HandleQuit);
        }

        protected override void Subscribe(GameEventsRelay relay)
        {
            relay.OnGameOver.AddListener(HandleGameOver);
            relay.OnShiftsCompleted.AddListener(HandleShiftsCompleted);
            relay.OnWorkDayStarted.AddListener(HandleWorkDayStarted);
        }

        protected override void Unsubscribe(GameEventsRelay relay)
        {
            relay.OnGameOver.RemoveListener(HandleGameOver);
            relay.OnShiftsCompleted.RemoveListener(HandleShiftsCompleted);
            relay.OnWorkDayStarted.RemoveListener(HandleWorkDayStarted);
        }

        protected override void OnBound()
        {
            base.OnBound();
            Redraw();
        }

        private void HandleWorkDayStarted(int day) => _day = day;
        private void HandleGameOver() => Show(isVictory: false);
        private void HandleShiftsCompleted(int lastDay) => Show(isVictory: true);

        // NOTE: Stays open for good, so time and the player stay stopped.
        private void Show(bool isVictory)
        {
            _isVictory = isVictory;
            Redraw();
            Open();
        }

        private void Redraw()
        {
            _titleLabel.text = _isVictory ? "You made it!" : "The inspector is here";
            _summaryLabel.text = _isVictory
                ? $"The kiosk survived all {_day} shifts."
                : $"Too many bad reviews. The inspector shut you down on day {_day}. Game over.";
        }

        // NOTE: The scene must be in the Build Profile's scene list, or Unity can't reload it.
        private void HandleRestart()
        {
            var scene = SceneManager.GetActiveScene();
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
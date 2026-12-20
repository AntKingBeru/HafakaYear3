// Hacking screen: one timed level on the 4x4 board, then – once passed – what it unlocked, with "Try level 2" and
// "Back to conversation". A failed level closes it at once (the customer has left).
using Hafaka.Core;
using Hafaka.MiniGame;
using Hafaka.Customers;
using Hafaka.UI.GridBoard;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.UI.Screens
{
    public class MiniGameScreen : UIScreen
    {
        [SerializeField] private MiniGameController controller;

        private Label _titleLabel;
        private Label _levelLabel;
        private Label _progressLabel;
        private Label _timerLabel;
        private Label _resultLabel;
        private Label _unlockedLabel;
        private VisualElement _playArea;
        private VisualElement _resultsArea;
        private Button _nextButton;
        private GridBoardElement _board;
        private GridDragManipulator _drag;
        private int _shownSeconds = -1; // NOTE: Last whole second drawn – the timer label only changes when this does.

        private void Awake()
        {
            if (!controller)
                Debug.LogError("[MiniGameScreen] Controller (MiniGameController) is not assigned.", this);
        }

        protected override void BindScreen()
        {
            _titleLabel = Find<Label>("title-label");
            _levelLabel = Find<Label>("level-label");
            _progressLabel = Find<Label>("progress-label");
            _timerLabel = Find<Label>("timer-label");
            _resultLabel = Find<Label>("result-label");
            _unlockedLabel = Find<Label>("unlocked-label");
            _playArea = Find<VisualElement>("play-area");
            _resultsArea = Find<VisualElement>("results-area");
            VisualElement boardHost = Find<VisualElement>("board-host");
            _nextButton = BindButton("next-button", HandleNext);
            BindButton("back-button", HandleBack);

            // NOTE: The board is built in code, so a fresh one goes into the fresh host on every UI reload.
            if (boardHost == null)
                return;
            _board = new GridBoardElement();
            _drag = new GridDragManipulator(_board.TryGetCell, HandleGrab, HandleDrag);
            _board.AddManipulator(_drag);
            boardHost.Clear();
            boardHost.Add(_board);
        }

        protected override void Subscribe(GameEventsRelay relay)
        {
            relay.OnMiniGameStarted.AddListener(HandleStarted);
            relay.OnMiniGamePatternLoaded.AddListener(HandlePatternLoaded);
            relay.OnMiniGameLevelPassed.AddListener(HandleLevelPassed);
            relay.OnMiniGameFailed.AddListener(HandleEnded);
            relay.OnMiniGameClosed.AddListener(HandleEnded);
            relay.OnMiniGameCancelled.AddListener(Close);
        }

        protected override void Unsubscribe(GameEventsRelay relay)
        {
            relay.OnMiniGameStarted.RemoveListener(HandleStarted);
            relay.OnMiniGamePatternLoaded.RemoveListener(HandlePatternLoaded);
            relay.OnMiniGameLevelPassed.RemoveListener(HandleLevelPassed);
            relay.OnMiniGameFailed.RemoveListener(HandleEnded);
            relay.OnMiniGameClosed.RemoveListener(HandleEnded);
            relay.OnMiniGameCancelled.RemoveListener(Close);
        }

        // NOTE: A reload mid-level redraws whatever state the controller is in.
        protected override void OnBound()
        {
            base.OnBound();
            Redraw();
        }

        // NOTE: Closed any other way (screen disabled) – the level must not keep running unseen.
        protected override void OnClosed()
        {
            _drag?.Stop();
            if (controller && controller.State != MiniGameState.Idle)
                controller.Cancel();
        }

        protected override void Update()
        {
            base.Update();
            if (IsOpen && IsBound)
                UpdateTimer();
        }

        // NOTE: Also raised for level 2 while the screen is already open – Open() then does nothing, and it just redraws.
        private void HandleStarted(CustomerData customer, RevealTier level)
        {
            _drag?.Stop();
            Open();
            Redraw();
        }

        private void HandlePatternLoaded(GridPattern pattern) => Redraw();

        private void HandleLevelPassed(MiniGameResult result)
        {
            _drag?.Stop();
            Redraw();
        }

        // NOTE: Failed (the customer leaves) or Back to conversation – the controller is already Idle.
        private void HandleEnded(MiniGameResult result) => Close();

        private void HandleNext() => controller.ContinueToNextLevel();
        private void HandleBack() => controller.Close();

        private bool HandleGrab(Vector2Int cell)
        {
            bool grabbed = controller.TryGrab(cell);
            if (grabbed)
                _board.Repaint();
            return grabbed;
        }

        // NOTE: Solved ends the drag – the next pattern's (or the results') redraw already happened.
        private bool HandleDrag(Vector2Int cell)
        {
            switch (controller.DragTo(cell))
            {
                case TraceOutcome.Solved:
                    return false;
                case TraceOutcome.Moved:
                    _board.Repaint();
                    return true;
                default:
                    return controller.State == MiniGameState.Playing; // NOTE: Blocked or paused – keep the drag.
            }
        }

        // NOTE: Name only – never the hidden status.
        private void Redraw()
        {
            if (!controller)
                return;
            bool showingResults = controller.State == MiniGameState.ShowingResults;
            int level = (int)controller.Level;

            _titleLabel.text = controller.Customer != null ? $"Hacking {controller.Customer.Name}" : "Hacking (test run)";
            _levelLabel.text = $"Level {level}";
            _progressLabel.text = $"Patterns: {controller.Score}/{controller.RequiredScore}";
            SetShown(_playArea, !showingResults);
            SetShown(_resultsArea, showingResults);
            _board.SetState(controller.CurrentPattern, controller.Path);
            _shownSeconds = -1;
            UpdateTimer();

            if (!showingResults)
                return;
            _resultLabel.text = $"Level {level} hacked!";
            _unlockedLabel.text = $"Level {level} info unlocked.";
            SetShown(_nextButton, controller.CanContinue);
        }

        private void UpdateTimer()
        {
            if (!controller || controller.State != MiniGameState.Playing)
                return;
            int seconds = Mathf.CeilToInt(controller.TimeRemaining);
            if (seconds == _shownSeconds)
                return;
            _shownSeconds = seconds;
            _timerLabel.text = $"Time: {seconds}";
        }
    }
}
using Hafaka.Core;
using Hafaka.Customers;
using Hafaka.MiniGame;
using Hafaka.UI.GridBoard;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.UI.Screens
{
    public class MiniGameScreen : UIScreen
    {
        [SerializeField] private MiniGameController controller;

        private Label _titleLabel;
        private Label _timerLabel;
        private Label _scoreLabel;
        private Label _resultLabel;
        private Label _tierLabel;
        private VisualElement _playArea;
        private VisualElement _resultsArea;
        private GridBoardElement _board;
        private GridDragManipulator _drag;
        private int _shownSeconds = -1;
        private bool _isClosePending;

        private void Awake()
        {
            if (!controller)
                Debug.LogError("[MiniGameScreen] Controller (MiniGameController) is not assigned.", this);
        }

        protected override void BindScreen()
        {
            _titleLabel = Find<Label>("title-label");
            _timerLabel = Find<Label>("timer-label");
            _scoreLabel = Find<Label>("score-label");
            _resultLabel = Find<Label>("result-label");
            _tierLabel = Find<Label>("tier-label");
            _playArea = Find<VisualElement>("play-area");
            _resultsArea = Find<VisualElement>("results-area");
            VisualElement boardHost = Find<VisualElement>("board-host");
            BindButton("continue-button", HandleContinue);
            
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
            relay.OnMiniGameTimeUp.AddListener(HandleTimeUp);
            relay.OnMiniGameClosed.AddListener(HandleClosed);
            relay.OnMiniGameCancelled.AddListener(Close);
        }

        protected override void Unsubscribe(GameEventsRelay relay)
        {
            relay.OnMiniGameStarted.RemoveListener(HandleStarted);
            relay.OnMiniGamePatternLoaded.RemoveListener(HandlePatternLoaded);
            relay.OnMiniGameTimeUp.RemoveListener(HandleTimeUp);
            relay.OnMiniGameClosed.RemoveListener(HandleClosed);
            relay.OnMiniGameCancelled.RemoveListener(Close);
        }
        
        protected override void OnBound()
        {
            base.OnBound();
            Redraw();
        }
        
        protected override void OnClosed()
        {
            _isClosePending = false;
            _drag?.Stop();
            if (controller && controller.State != MiniGameState.Idle)
                controller.Cancel();
        }

        protected override void Update()
        {
            base.Update();
            if (_isClosePending)
            {
                _isClosePending = false;
                Close();
                return;
            }
            if (IsOpen && IsBound)
                UpdateTimer();
        }

        private void HandleStarted(CustomerData customer)
        {
            _isClosePending = false;
            Open();
            Redraw();
        }

        private void HandlePatternLoaded(GridPattern pattern) => Redraw();

        private void HandleTimeUp(MiniGameResult result)
        {
            _drag?.Stop();
            Redraw();
        }
        
        private void HandleClosed(MiniGameResult result) => _isClosePending = true;

        private void HandleContinue() => controller.Close();

        private bool HandleGrab(Vector2Int cell)
        {
            bool grabbed = controller.TryGrab(cell);
            if (grabbed)
                _board.Repaint();
            return grabbed;
        }
        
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
                    return controller.State == MiniGameState.Playing;
            }
        }

        private void Redraw()
        {
            if (!controller)
                return;
            bool showingResults = controller.State == MiniGameState.ShowingResults;
            
            _titleLabel.text = controller.Customer != null ? $"Reading {controller.Customer.Name}" : "Mini-game (test run)";
            SetShown(_playArea, !showingResults);
            SetShown(_resultsArea, showingResults);
            _board.SetState(controller.CurrentPattern, controller.Path);
            _scoreLabel.text = $"Solved: {controller.Score}";
            _shownSeconds = -1;
            UpdateTimer();

            if (!showingResults)
                return;
            MiniGameResult result = controller.LastResult;
            _resultLabel.text = $"Time's up! Patterns solved: {result.Score}";
            _tierLabel.text = DescribeTier(result.Tier);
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

        private static string DescribeTier(RevealTier tier) => tier switch
        {
            RevealTier.Level2 => "Unlocked: level 1 and level 2 info",
            RevealTier.Level1 => "Unlocked: level 1 info",
            _ => "Unlocked: nothing extra"
        };
    }
}
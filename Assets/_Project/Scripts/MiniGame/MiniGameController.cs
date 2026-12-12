using System.Collections.Generic;
using Hafaka.Core;
using Hafaka.Customers;
using UnityEngine;

namespace Hafaka.MiniGame
{
    public class MiniGameController : MonoBehaviour
    {
        [Tooltip("The auto-filled library in Assets/_Project/Data/MiniGame")]
        [SerializeField] private GridPatternLibrary library;

        private readonly CountdownTimer _timer = new();
        private readonly PathTracer _tracer = new();
        private PatternDeck _deck;
        private bool _isPaused;
        
        public MiniGameState State { get; private set; } = MiniGameState.Idle;
        public CustomerData Customer { get; private set; }
        public int Score { get; private set; }
        public GridPattern CurrentPattern { get; private set; }
        public IReadOnlyList<Vector2Int> Path => _tracer.Path;
        public float TimeRemaining => _timer.Remaining;
        public MiniGameResult LastResult { get; private set; }
        
        private bool CanTakeInput => State == MiniGameState.Playing && !_isPaused && CurrentPattern;

        private void Awake()
        {
            if (!library)
                Debug.LogError("[MiniGameController] Library is not assigned – run Hafaka → Sync Data Lists and assign GridPatternLibrary.", this);

            _deck = new PatternDeck(library ? library.Patterns : null);
        }

        private void OnEnable()
        {
            if (!GameEventsRelay.TryGet(out GameEventsRelay relay))
                return;
            relay.OnPauseChanged.AddListener(HandlePauseChanged);
            relay.OnCustomerLeft.AddListener(HandleCustomerLeft);
        }

        private void OnDisable()
        {
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
            {
                relay.OnPauseChanged.RemoveListener(HandlePauseChanged);
                relay.OnCustomerLeft.RemoveListener(HandleCustomerLeft);
            }

            Cancel();
        }

        private void Update()
        {
            if (State != MiniGameState.Playing || _isPaused)
                return;

            if (_timer.Tick(Time.unscaledDeltaTime))
                Finish();
        }

        public void Begin(CustomerData customer)
        {
            if (State != MiniGameState.Idle)
            {
                Debug.LogWarning("[MiniGameController] A mini-game is already running.", this);
                return;
            }
            
            Customer = customer;
            Score = 0;
            CurrentPattern = null;
            _tracer.Reset(null);
            State = MiniGameState.Playing;
            _timer.Restart(GameConfig.MiniGame.DurationSeconds);

            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnMiniGameStarted.Invoke(customer);
            
            if (State != MiniGameState.Playing)
                return;
            
            if (!LoadNextPattern())
            {
                Debug.LogError("[MiniGameController] No playable patterns – create some in Hafaka → Pattern Studio.", this);
                Finish();
            }
        }

        public bool TryGrab(Vector2Int cell) => CanTakeInput && _tracer.TryGrab(cell);

        public TraceOutcome DragTo(Vector2Int cell)
        {
            if (!CanTakeInput || !_tracer.DragTo(cell))
                return TraceOutcome.Ignored;

            if (!_tracer.IsSolved)
                return TraceOutcome.Moved;

            Score++;
            LoadNextPattern();
            return TraceOutcome.Solved;
        }

        public void Close()
        {
            if (State != MiniGameState.ShowingResults)
                return;
            
            MiniGameResult result = LastResult;
            ResetToIdle();
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnMiniGameClosed.Invoke(result);
        }

        public void Cancel()
        {
            if (State == MiniGameState.Idle)
                return;

            ResetToIdle();
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnMiniGameCancelled.Invoke();
        }

        private bool LoadNextPattern()
        {
            CurrentPattern = _deck.Draw();
            if (!CurrentPattern)
                return false;
            
            _tracer.Reset(CurrentPattern);
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnMiniGamePatternLoaded.Invoke(CurrentPattern);
            
            return true;
        }

        private void Finish()
        {
            _timer.Stop();
            State = MiniGameState.ShowingResults;
            LastResult = new MiniGameResult(Customer, Score, GameConfig.MiniGame.GetTier(Score));
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnMiniGameTimeUp.Invoke(LastResult);
        }
        
        private void ResetToIdle()
        {
            _timer.Stop();
            State = MiniGameState.Idle;
            Customer = null;
            CurrentPattern = null;
            _tracer.Reset(null);
        }
        
        private void HandlePauseChanged(bool isPaused) => _isPaused = isPaused;

        private void HandleCustomerLeft(CustomerData customer, CustomerLeaveReason reason)
        {
            if (State != MiniGameState.Idle && Customer != null && customer == Customer)
                Cancel();
        }
        
        [ContextMenu("Test - Play mini-game")]
        private void TestPlay()
        {
            if (!Application.isPlaying)
            {
                Debug.Log("[MiniGameController] Enter Play Mode first.", this);
                return;
            }
            Begin(null);
        }
    }
}
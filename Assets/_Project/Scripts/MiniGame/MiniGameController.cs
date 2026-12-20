// Runs one timed hacking level: deals patterns, applies the player's line, passes the level as soon as enough patterns
// are solved and fails it when time runs out. The UI only forwards cells and reads state from here.
using System.Collections.Generic;
using Hafaka.Core;
using Hafaka.Customers;
using UnityEngine;

namespace Hafaka.MiniGame
{
    public class MiniGameController : MonoBehaviour
    {
        [Tooltip("The auto-filled library in Assets/_Project/Data/MiniGame.")]
        [SerializeField] private GridPatternLibrary library;

        private readonly CountdownTimer _timer = new();
        private readonly PathTracer _tracer = new();
        private PatternDeck _deck; // NOTE: Kept for the whole session, so patterns keep cycling across levels and customers.
        private bool _isPaused; // NOTE: The ESC pause stops the countdown and input.

        public MiniGameState State { get; private set; } = MiniGameState.Idle;
        public CustomerData Customer { get; private set; } // NOTE: Null in test runs.
        public RevealTier Level { get; private set; }
        public int Score { get; private set; }
        public int RequiredScore { get; private set; }
        public GridPattern CurrentPattern { get; private set; }
        public IReadOnlyList<Vector2Int> Path => _tracer.Path;
        public float TimeRemaining => _timer.Remaining;
        // NOTE: Valid from a level's end until the next level starts.
        public MiniGameResult LastResult { get; private set; }
        public bool HasPatterns => _deck is { Count: > 0 };
        // NOTE: True while showing a passed level 1 – "Try level 2" is offered.
        public bool CanContinue => State == MiniGameState.ShowingResults && LastResult is { Passed: true, Level: < RevealTier.Level2 };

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
            Cancel(); // NOTE: Never leave the screen waiting on a controller that's gone.
        }

        // NOTE: Real seconds – the in-game clock is frozen while the screen is open anyway.
        private void Update()
        {
            if (State != MiniGameState.Playing || _isPaused)
                return;
            if (_timer.Tick(Time.unscaledDeltaTime))
                Fail();
        }

        // NOTE: Starts a level. False (and nothing happens) if a level is already running or there are no playable patterns.
        public bool Begin(CustomerData customer, RevealTier level)
        {
            if (State != MiniGameState.Idle)
            {
                Debug.LogWarning("[MiniGameController] A hacking level is already running.", this);
                return false;
            }
            if (!HasPatterns)
            {
                Debug.LogError("[MiniGameController] No playable patterns – create some in Hafaka → Pattern Studio.", this);
                return false;
            }

            StartLevel(customer, level == RevealTier.None ? RevealTier.Level1 : level);
            return true;
        }

        // NOTE: "Try level 2" – straight into the next level, with no Closed event in between (patience stays paused).
        public void ContinueToNextLevel()
        {
            if (!CanContinue)
                return;
            CustomerData customer = Customer;
            RevealTier next = LastResult.Level + 1;
            ResetToIdle();
            StartLevel(customer, next);
        }

        // NOTE: Press on a cell. True = the drag may continue (the cell is on the line).
        public bool TryGrab(Vector2Int cell) => CanTakeInput && _tracer.TryGrab(cell);

        // NOTE: Pointer moved into 'cell'. Each solve counts; reaching the target passes the level at once.
        public TraceOutcome DragTo(Vector2Int cell)
        {
            if (!CanTakeInput || !_tracer.DragTo(cell))
                return TraceOutcome.Ignored;
            if (!_tracer.IsSolved)
                return TraceOutcome.Moved;

            Score++;
            if (Score >= RequiredScore)
                Pass();
            else
                LoadNextPattern(); // NOTE: Can't fail here – the deck held at least this pattern.
            return TraceOutcome.Solved;
        }

        // NOTE: "Back to conversation" after a passed level. Raises OnMiniGameClosed.
        public void Close()
        {
            if (State != MiniGameState.ShowingResults)
                return;
            MiniGameResult result = LastResult;
            ResetToIdle();
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnMiniGameClosed.Invoke(result);
        }

        // NOTE: Stops without a result (customer left, screen disabled). No penalty.
        public void Cancel()
        {
            if (State == MiniGameState.Idle)
                return;
            ResetToIdle();
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnMiniGameCancelled.Invoke();
        }

        private void StartLevel(CustomerData customer, RevealTier level)
        {
            Customer = customer;
            Level = level;
            Score = 0;
            RequiredScore = GameConfig.MiniGame.GetRequiredPatterns(level);
            CurrentPattern = null;
            _tracer.Reset(null);
            State = MiniGameState.Playing;
            _timer.Restart(GameConfig.MiniGame.DurationSeconds);

            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnMiniGameStarted.Invoke(customer, level);
            if (State != MiniGameState.Playing)
                return; // NOTE: A listener canceled it.

            LoadNextPattern(); // NOTE: Can't fail – HasPatterns was checked in Begin.
        }

        private void LoadNextPattern()
        {
            CurrentPattern = _deck.Draw();
            if (!CurrentPattern)
                return;

            _tracer.Reset(CurrentPattern);
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnMiniGamePatternLoaded.Invoke(CurrentPattern);
        }

        private void Pass()
        {
            _timer.Stop();
            State = MiniGameState.ShowingResults;
            LastResult = new MiniGameResult(Customer, Level, Score, RequiredScore, true);
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnMiniGameLevelPassed.Invoke(LastResult);
        }

        // NOTE: Idle BEFORE the event – a listener sends the customer away, and that must find nothing left to cancel.
        private void Fail()
        {
            LastResult = new MiniGameResult(Customer, Level, Score, RequiredScore, false);
            ResetToIdle();
            if (GameEventsRelay.TryGet(out GameEventsRelay relay))
                relay.OnMiniGameFailed.Invoke(LastResult);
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

        // NOTE: Component ⋮ menu – plays a level with no customer (a fail just closes the screen).
        [ContextMenu("Test - Play level 1")]
        private void TestPlayLevel1() => TestPlay(RevealTier.Level1);

        [ContextMenu("Test - Play level 2")]
        private void TestPlayLevel2() => TestPlay(RevealTier.Level2);

        private void TestPlay(RevealTier level)
        {
            if (!Application.isPlaying)
            {
                Debug.Log("[MiniGameController] Enter Play Mode first.", this);
                return;
            }
            Begin(null, level);
        }
    }
}
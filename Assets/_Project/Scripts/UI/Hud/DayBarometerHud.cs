// HUD barometer: a glass tube that fills as the shift passes, with a notch where the kiosk opens. Shows no clock time.
using Hafaka.Core;
using Hafaka.Shifts;
using Hafaka.TimeSystem;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.UI.Hud
{
    public class DayBarometerHud : UIView
    {
        [SerializeField] private GameClock clock;

        private Label _label;
        private VisualElement _fill;
        private VisualElement _openMark;
        private int _day; // NOTE: 0 = before the first shift.
        private DayPhase _phase = DayPhase.None;

        private void Awake()
        {
            if (!clock)
                Debug.LogError("[DayBarometerHud] Clock is not assigned.", this);
        }

        protected override void Bind()
        {
            _label = Find<Label>("day-label");
            _fill = Find<VisualElement>("barometer-fill");
            _openMark = Find<VisualElement>("barometer-open-mark");
        }

        protected override void Subscribe(GameEventsRelay relay) => relay.OnDayPhaseChanged.AddListener(HandleDayPhaseChanged);
        protected override void Unsubscribe(GameEventsRelay relay) => relay.OnDayPhaseChanged.RemoveListener(HandleDayPhaseChanged);

        protected override void OnBound() => Redraw();

        private void HandleDayPhaseChanged(int day, DayPhase phase)
        {
            _day = day;
            _phase = phase;
            Redraw();
        }

        // NOTE: Read every frame, so the level rises smoothly.
        private void Update()
        {
            if (IsBound)
                RedrawLevel();
        }

        private void Redraw()
        {
            _label.text = _day > 0 ? $"Day {_day}\n{PhaseName(_phase)}" : PhaseName(_phase);

            var shift = GameConfig.Shifts.GetDay(_day);
            SetShown(_openMark, shift.HasPrep);
            _openMark.style.bottom = Length.Percent(100f * shift.PrepSeconds / shift.TotalSeconds);
            RedrawLevel();
        }

        private void RedrawLevel()
        {
            var level = clock && _day > 0 ? clock.CurrentSecond / GameConfig.Shifts.GetDay(_day).TotalSeconds : 0f;
            _fill.style.height = Length.Percent(100f * Mathf.Clamp01(level));
        }

        private static string PhaseName(DayPhase phase) => phase switch
        {
            DayPhase.Prep => "Getting ready",
            DayPhase.CustomerHours => "Open",
            DayPhase.AfterHours => "Closed - use the PC",
            DayPhase.Summary => "Closed",
            _ => "Starting"
        };
    }
}
using Hafaka.Core;
using Hafaka.Shifts;
using Hafaka.TimeSystem;
using UnityEngine.UIElements;

namespace Hafaka.UI.Hud
{
    public class ClockHud : UIView
    {
        private Label _label;
        private int _day;
        private string _phase = "Starting";
        private string _time = "--:--";

        protected override void Bind() => _label = Find<Label>("clock-label");

        protected override void Subscribe(GameEventsRelay relay)
        {
            relay.OnDayPhaseChanged.AddListener(HandleDayPhaseChanged);
            relay.OnMinuteTick.AddListener(HandleMinuteTick);
        }

        protected override void Unsubscribe(GameEventsRelay relay)
        {
            relay.OnDayPhaseChanged.RemoveListener(HandleDayPhaseChanged);
            relay.OnMinuteTick.RemoveListener(HandleMinuteTick);
        }

        protected override void OnBound() => Redraw();
        
        private void HandleDayPhaseChanged(int day, DayPhase phase)
        {
            _day = day;
            _phase = PhaseName(phase);
            if (phase == DayPhase.Supplier)
                _time = "--:--";
            Redraw();
        }

        private void HandleMinuteTick(GameTime time)
        {
            _time = $"{time.Hour:00}:{time.Minute:00}";
            Redraw();
        }

        private void Redraw() => _label.text = _day > 0 ? $"Day {_day} | {_phase} | {_time}" : _phase;

        private static string PhaseName(DayPhase phase) => phase switch
        {
            DayPhase.Supplier => "Supplier",
            DayPhase.Prep => "Getting ready",
            DayPhase.CustomerHours => "Open",
            DayPhase.AfterHours => "After hours",
            DayPhase.Summary => "Closed",
            _ => "Starting"
        };
    }
}
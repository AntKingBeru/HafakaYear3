using Hafaka.Core;
using Hafaka.Shifts;
using Hafaka.TimeSystem;
using UnityEngine.UIElements;

namespace Hafaka.UI.Hud
{
    public class ClockHud : UIView
    {
        private Label _label;
        private int _day; // NOTE: 0 = before the first work day.
        private string _phase = "Getting ready";
        private string _time = "--:--";

        protected override void Bind() => _label = Find<Label>("clock-label");

        protected override void Subscribe(GameEventsRelay relay)
        {
            relay.OnWorkDayStarted.AddListener(HandleWorkDayStarted);
            relay.OnShiftStarted.AddListener(HandleShiftStarted);
            relay.OnShiftEnded.AddListener(HandleShiftEnded);
            relay.OnMinuteTick.AddListener(HandleMinuteTick);
        }

        protected override void Unsubscribe(GameEventsRelay relay)
        {
            relay.OnWorkDayStarted.RemoveListener(HandleWorkDayStarted);
            relay.OnShiftStarted.RemoveListener(HandleShiftStarted);
            relay.OnShiftEnded.RemoveListener(HandleShiftEnded);
            relay.OnMinuteTick.RemoveListener(HandleMinuteTick);
        }

        protected override void OnBound() => Redraw();

        private void HandleWorkDayStarted(int day)
        {
            _day = day;
            _phase = "Supplier";
            _time = "--:--";
            Redraw();
        }

        private void HandleShiftStarted(ShiftId shift)
        {
            _day = shift.Day;
            _phase = shift.Type == ShiftType.Day ? "Day shift" : "Night shift";
            Redraw();
        }

        private void HandleShiftEnded(ShiftId shift)
        {
            _phase = "Closed";
            Redraw();
        }

        private void HandleMinuteTick(GameTime time)
        {
            _time = $"{time.Hour:00}:{time.Minute:00}";
            Redraw();
        }

        private void Redraw() => _label.text = _day > 0 ? $"Day {_day} | {_phase} | {_time}" : _phase;
    }
}
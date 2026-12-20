// HUD suspicion meter: a bar (never a number) that fills with suspicion, divided into sections of 20 points.
using Hafaka.Core;
using Hafaka.Reviews;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.UI.Hud
{
    public class SuspicionMeterHud : UIView
    {
        private const string DividerClass = "suspicion-divider";
        private const string DangerClass = "suspicion-fill--danger";

        [Tooltip("The SuspicionMeter on GameFlow. Read when the UI binds – after a scene load that's later than its first announcement.")]
        [SerializeField] private SuspicionMeter meter;

        private VisualElement _track;
        private VisualElement _fill;
        private int? _value; // NOTE: Last known value, kept so a UI reload can redraw it. Null = unknown yet.

        private void Awake()
        {
            if (!meter)
                Debug.LogError("[SuspicionMeterHud] Meter is not assigned – the bar shows the start value until the first review.", this);
        }

        protected override void Bind()
        {
            _track = Find<VisualElement>("suspicion-track");
            _fill = Find<VisualElement>("suspicion-fill");
        }

        protected override void Subscribe(GameEventsRelay relay) => relay.OnSuspicionChanged.AddListener(HandleSuspicionChanged);
        protected override void Unsubscribe(GameEventsRelay relay) => relay.OnSuspicionChanged.RemoveListener(HandleSuspicionChanged);

        // NOTE: Pull, then push: the current value now, every change after via OnSuspicionChanged.
        // Dividers are built from the config, so changing the section size needs no UXML edit.
        protected override void OnBound()
        {
            if (meter)
                _value = meter.Value;
            BuildDividers();
            Redraw();
        }

        private void HandleSuspicionChanged(int value)
        {
            _value = value;
            Redraw();
        }

        private void BuildDividers()
        {
            foreach (var old in _track.Query(className: DividerClass).ToList())
                old.RemoveFromHierarchy();

            SuspicionConfig config = GameConfig.Suspicion;
            for (var points = config.SectionPoints; points < config.MaxPoints; points += config.SectionPoints)
            {
                var divider = new VisualElement { pickingMode = PickingMode.Ignore };
                divider.AddToClassList(DividerClass);
                divider.style.left = Length.Percent(100f * points / config.MaxPoints);
                _track.Add(divider); // NOTE: Added after the fill, so dividers draw on top of it.
            }
        }

        private void Redraw()
        {
            SuspicionConfig config = GameConfig.Suspicion;
            float value = _value ?? config.ClampedStart;
            _fill.style.width = Length.Percent(Mathf.Clamp01(value / config.MaxPoints) * 100f);
            // NOTE: Red in the last section – one more bad review may bring the inspector.
            _fill.EnableInClassList(DangerClass, value >= config.MaxPoints - config.SectionPoints);
        }
    }
}
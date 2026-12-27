// Starts each day's item market: applies the day's ban changes and, from day 2 on, publishes the newspaper about them.
using Hafaka.Core;
using Hafaka.Items;
using UnityEngine;

namespace Hafaka.News
{
    public class NewsDesk : MonoBehaviour
    {
        // NOTE: Swap this for another IBanChangeSource when bans follow the most-bought item.
        private readonly IBanChangeSource _changes = new ScheduledBanChanges();

        // NOTE: Null until the first issue (day 2).
        public NewspaperIssue CurrentIssue { get; private set; }
        public bool HasUnread { get; private set; }

        // NOTE: Both ends: Restart begins clean, and the Data Studio shows the original bans after leaving Play.
        private void Awake() => ItemMarket.Reset();
        private void OnDestroy() => ItemMarket.Reset();

        // NOTE: Called by ShiftCycleController before customers or deliveries.
        public void StartDay(int day)
        {
            ItemMarket.BeginDay(day);
            if (day <= 1)
                return;

            var changes = _changes.GetChanges(day);
            // NOTE: Both checked against yesterday's list, before either change is applied.
            var banned = Validate(changes.Banned, mustBeBanned: false, day);
            var unbanned = Validate(changes.Unbanned, mustBeBanned: true, day);
            ItemMarket.SetBanned(banned, true);
            ItemMarket.SetBanned(unbanned, false);

            CurrentIssue = new NewspaperIssue(day, banned, unbanned);
            HasUnread = true;
            if (GameEventsRelay.TryGet(out var relay))
                relay.OnNewspaperPublished.Invoke(CurrentIssue);
        }

        // NOTE: The PC calls this when the newspaper is opened.
        public void MarkRead() => HasUnread = false;

        // NOTE: Null (and a warning) for a change that changes nothing, so the newspaper never prints it.
        private ItemDefinition Validate(ItemDefinition item, bool mustBeBanned, int day)
        {
            if (!item || item.IsBanned == mustBeBanned)
                return item;
            Debug.LogWarning($"[NewsDesk] Day {day}: {item.DisplayName} is already {(mustBeBanned ? "legal" : "banned")} – change skipped. " +
                             "Check GameConfig → Shifts → Days.", this);
            return null;
        }
    }
}
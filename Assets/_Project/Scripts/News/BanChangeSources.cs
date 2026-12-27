// Where a day's ban changes come from (Strategy). Now: the designer's picks in GameConfig. Later: most-bought item + chance.
using Hafaka.Core;
using Hafaka.Items;

namespace Hafaka.News
{
    public readonly struct BanChanges
    {
        public readonly ItemDefinition Banned; // NOTE: Null = nothing newly banned.
        public readonly ItemDefinition Unbanned; // NOTE: Null = nothing newly unbanned.

        public BanChanges(ItemDefinition banned, ItemDefinition unbanned)
        {
            Banned = banned;
            Unbanned = unbanned;
        }
    }

    public interface IBanChangeSource
    {
        BanChanges GetChanges(int day);
    }

    public class ScheduledBanChanges : IBanChangeSource
    {
        public BanChanges GetChanges(int day)
        {
            var shift = GameConfig.Shifts.GetDay(day);
            return new BanChanges(shift.NewlyBannedItem, shift.NewlyUnbannedItem);
        }
    }
}
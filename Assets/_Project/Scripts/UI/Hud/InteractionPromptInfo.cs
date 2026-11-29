// What the interaction prompt shows for one target: a title, an optional detail line and what Interact will do.
namespace Hafaka.UI.Hud
{
    public readonly struct InteractionPromptInfo
    {
        public readonly string Title;
        public readonly string Detail; // NOTE: Null = no detail line.
        public readonly string Action;
        public readonly bool IsWarning; // NOTE: true = title drawn in red (banned items).

        public InteractionPromptInfo(string title, string detail, string action, bool isWarning = false)
        {
            Title = title;
            Detail = detail;
            Action = action;
            IsWarning = isWarning;
        }
    }
}
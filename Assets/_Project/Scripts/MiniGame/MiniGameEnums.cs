// Shared mini-game enums: the controller's state, what a drag did, and the customer info levels hacking unlocks.
namespace Hafaka.MiniGame
{
    // NOTE: ShowingResults = a level was passed and the screen waits for "Try level 2" / "Back to conversation".
    public enum MiniGameState { Idle, Playing, ShowingResults }

    // NOTE: Returned by MiniGameController.DragTo so the board knows whether to repaint or end the drag.
    public enum TraceOutcome { Ignored, Moved, Solved }

    // NOTE: Also the hacking level: passing Level1 unlocks the customer's Level 1 text, Level2 their Level 2 text.
    public enum RevealTier { None, Level1, Level2 }
}
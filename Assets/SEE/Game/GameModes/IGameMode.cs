using System;

namespace SEE.Game.GameModes
{
    /// <summary>
    /// A game mode that can be started from the game mode menu.
    /// Each game mode keeps its own mechanics (checkpoints, scores, timers,
    /// invitation screens, ...) to itself. The <see cref="GameModeManager"/>
    /// is only responsible for starting and stopping it.
    /// </summary>
    public interface IGameMode
    {
        /// <summary>
        /// The name shown in the game mode menu.
        /// </summary>
        string DisplayName { get; }

        /// <summary>
        /// A short description shown in the game mode menu.
        /// </summary>
        string Description { get; }

        /// <summary>
        /// Whether this game mode can be played with the given <paramref name="scale"/>.
        /// </summary>
        /// <param name="scale">The current size of the player.</param>
        /// <returns>True if the mode should be offered for <paramref name="scale"/>.</returns>
        bool SupportsScale(PlayerScale scale);

        /// <summary>
        /// Starts the game mode. Called by the <see cref="GameModeManager"/>.
        /// </summary>
        void StartMode();

        /// <summary>
        /// Stops the game mode and removes everything it created,
        /// so that the player is back in normal SEE afterwards.
        /// Called by the <see cref="GameModeManager"/>.
        /// </summary>
        void StopMode();

        /// <summary>
        /// Raised by the game mode itself when the game is over
        /// (e.g., the race is finished). The manager then stops the mode.
        /// </summary>
        event Action Finished;
    }
}

using System;
using UnityEngine;

namespace SEE.Game.GameModes
{
    /// <summary>
    /// A game mode that does nothing but log messages.
    /// Only meant to test the menu and the <see cref="GameModeManager"/>;
    /// remove it once real game modes exist.
    /// </summary>
    public class DummyGameMode : IGameMode
    {
        /// <inheritdoc/>
        public string DisplayName => "Test Mode";

        /// <inheritdoc/>
        public string Description => "Logs a message on start and stop.";

        /// <inheritdoc/>
        public event Action Finished;

        /// <inheritdoc/>
        public bool SupportsScale(PlayerScale scale) => true;

        /// <inheritdoc/>
        public void StartMode()
        {
            Debug.Log("Test mode started.\n");
        }

        /// <inheritdoc/>
        public void StopMode()
        {
            Debug.Log("Test mode stopped.\n");
        }

        /// <summary>
        /// Ends the game as if it had been won.
        /// </summary>
        public void Finish()
        {
            Finished?.Invoke();
        }

        /// <summary>
        /// Registers the test mode when the game starts.
        /// </summary>
        [RuntimeInitializeOnLoadMethod]
        private static void RegisterOnLoad()
        {
            GameModeManager.Register(new DummyGameMode());
        }
    }
}

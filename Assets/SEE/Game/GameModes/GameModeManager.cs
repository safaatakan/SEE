using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SEE.Game.GameModes
{
    /// <summary>
    /// Keeps track of all available game modes and of the one currently running.
    /// Starts and stops game modes; it does not know anything about their mechanics.
    /// </summary>
    public static class GameModeManager
    {
        /// <summary>
        /// All registered game modes.
        /// </summary>
        private static readonly List<IGameMode> gameModes = new();

        /// <summary>
        /// The game mode currently running, or null if the player is in normal SEE.
        /// </summary>
        public static IGameMode Current { get; private set; }

        /// <summary>
        /// True if a game mode is currently running.
        /// </summary>
        public static bool IsRunning => Current != null;

        /// <summary>
        /// Raised after a game mode was started.
        /// </summary>
        public static event Action<IGameMode> ModeStarted;

        /// <summary>
        /// Raised after a game mode was stopped and the player is back in normal SEE.
        /// </summary>
        public static event Action<IGameMode> ModeStopped;

        /// <summary>
        /// Registers <paramref name="mode"/> so that it appears in the game mode menu.
        /// Registering the same mode twice has no effect.
        /// </summary>
        /// <param name="mode">The game mode to register.</param>
        public static void Register(IGameMode mode)
        {
            if (mode == null)
            {
                throw new ArgumentNullException(nameof(mode));
            }
            if (!gameModes.Contains(mode))
            {
                gameModes.Add(mode);
            }
        }

        /// <summary>
        /// Removes <paramref name="mode"/> from the game mode menu.
        /// If it is currently running, it is stopped first.
        /// </summary>
        /// <param name="mode">The game mode to unregister.</param>
        public static void Unregister(IGameMode mode)
        {
            if (Current == mode)
            {
                Stop();
            }
            gameModes.Remove(mode);
        }

        /// <summary>
        /// Returns all game modes that can be played with the given <paramref name="scale"/>.
        /// </summary>
        /// <param name="scale">The current size of the player.</param>
        /// <returns>The matching game modes, in registration order.</returns>
        public static IReadOnlyList<IGameMode> AvailableFor(PlayerScale scale)
        {
            return gameModes.Where(mode => mode.SupportsScale(scale)).ToList();
        }

        /// <summary>
        /// Starts <paramref name="mode"/>. A game mode that is already running is stopped first.
        /// </summary>
        /// <param name="mode">The game mode to start.</param>
        public static void Start(IGameMode mode)
        {
            if (mode == null)
            {
                throw new ArgumentNullException(nameof(mode));
            }
            if (IsRunning)
            {
                Stop();
            }
            Current = mode;
            mode.Finished += OnFinished;
            try
            {
                mode.StartMode();
            }
            catch (Exception e)
            {
                Debug.LogError($"Game mode '{mode.DisplayName}' could not be started: {e}\n");
                mode.Finished -= OnFinished;
                Current = null;
                return;
            }
            if (Current != mode)
            {
                // The mode finished already while starting (e.g., nothing to play).
                return;
            }
            ModeStarted?.Invoke(mode);
        }

        /// <summary>
        /// Stops the running game mode, if any, and returns to normal SEE.
        /// </summary>
        public static void Stop()
        {
            if (!IsRunning)
            {
                return;
            }
            IGameMode mode = Current;
            mode.Finished -= OnFinished;
            Current = null;
            try
            {
                mode.StopMode();
            }
            catch (Exception e)
            {
                Debug.LogError($"Game mode '{mode.DisplayName}' could not be stopped cleanly: {e}\n");
            }
            ModeStopped?.Invoke(mode);
        }

        /// <summary>
        /// Called when the running game mode reports that it is finished.
        /// </summary>
        private static void OnFinished()
        {
            Stop();
        }
    }
}

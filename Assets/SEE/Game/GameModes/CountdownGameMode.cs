using System;
using SEE.UI.Notification;
using UnityEngine;

namespace SEE.Game.GameModes
{
    /// <summary>
    /// A simple demo game mode: a countdown that reports the remaining time
    /// and ends the game when it reaches zero. Shows that a mode can end
    /// itself via <see cref="Finished"/>.
    /// </summary>
    public class CountdownGameMode : IGameMode
    {
        /// <summary>
        /// Length of the countdown in seconds.
        /// </summary>
        private const float duration = 30f;

        /// <summary>
        /// The time (<see cref="Time.time"/>) at which the countdown ends.
        /// </summary>
        private float endTime;

        /// <summary>
        /// Whether the warning for the last ten seconds was already shown.
        /// </summary>
        private bool tenSecondsShown;

        /// <inheritdoc/>
        public string DisplayName => "Countdown (30 s)";

        /// <inheritdoc/>
        public string Description => "A 30 second countdown that ends the game by itself.";

        /// <inheritdoc/>
        public event Action Finished;

        /// <inheritdoc/>
        public bool SupportsScale(PlayerScale scale) => true;

        /// <inheritdoc/>
        public void StartMode()
        {
            endTime = Time.time + duration;
            tenSecondsShown = false;
            GameModeTicker.Tick += OnTick;
            ShowNotification.Info("Countdown", $"You have {duration:F0} seconds. Go!", 4f);
        }

        /// <inheritdoc/>
        public void StopMode()
        {
            GameModeTicker.Tick -= OnTick;
        }

        /// <summary>
        /// Checks every frame how much time is left.
        /// </summary>
        private void OnTick()
        {
            float remaining = endTime - Time.time;
            if (!tenSecondsShown && remaining <= 10f)
            {
                tenSecondsShown = true;
                ShowNotification.Warn("Countdown", "10 seconds left!", 3f);
            }
            if (remaining <= 0f)
            {
                ShowNotification.Success("Countdown", "Time is up!", 4f);
                Finished?.Invoke();
            }
        }

        /// <summary>
        /// Registers this game mode when the game starts.
        /// </summary>
        [RuntimeInitializeOnLoadMethod]
        private static void RegisterOnLoad()
        {
            GameModeManager.Register(new CountdownGameMode());
        }
    }
}

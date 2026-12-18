using System;
using SEE.UI.Notification;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SEE.Game.GameModes
{
    /// <summary>
    /// A simple demo game mode: after a random delay the player is told to press
    /// the Enter key as fast as possible. The reaction time is reported and the
    /// game ends. Pressing too early counts as a false start.
    /// </summary>
    public class ReactionTestGameMode : IGameMode
    {
        /// <summary>
        /// Shortest delay before the signal in seconds.
        /// </summary>
        private const float minDelay = 2f;

        /// <summary>
        /// Longest delay before the signal in seconds.
        /// </summary>
        private const float maxDelay = 5f;

        /// <summary>
        /// The key the player has to press.
        /// </summary>
        private const Key reactionKey = Key.Enter;

        /// <summary>
        /// The time (<see cref="Time.time"/>) at which the signal is shown.
        /// </summary>
        private float signalTime;

        /// <summary>
        /// Whether the signal was shown already.
        /// </summary>
        private bool signalShown;

        /// <inheritdoc/>
        public string DisplayName => "Reaction Test";

        /// <inheritdoc/>
        public string Description => "Press Enter as soon as the signal appears.";

        /// <inheritdoc/>
        public event Action Finished;

        /// <inheritdoc/>
        public bool SupportsScale(PlayerScale scale) => true;

        /// <inheritdoc/>
        public void StartMode()
        {
            signalShown = false;
            signalTime = Time.time + UnityEngine.Random.Range(minDelay, maxDelay);
            GameModeTicker.Tick += OnTick;
            ShowNotification.Info("Reaction Test", "Wait for the signal, then press Enter.", 3f);
        }

        /// <inheritdoc/>
        public void StopMode()
        {
            GameModeTicker.Tick -= OnTick;
        }

        /// <summary>
        /// Shows the signal at the right time and measures the reaction.
        /// </summary>
        private void OnTick()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }
            bool pressed = keyboard[reactionKey].wasPressedThisFrame;

            if (!signalShown)
            {
                if (pressed)
                {
                    ShowNotification.Error("Reaction Test", "Too early! Game over.", 4f);
                    Finished?.Invoke();
                }
                else if (Time.time >= signalTime)
                {
                    signalShown = true;
                    ShowNotification.Success("Reaction Test", "NOW! Press Enter!", 3f);
                }
            }
            else if (pressed)
            {
                float milliseconds = (Time.time - signalTime) * 1000f;
                ShowNotification.Success("Reaction Test", $"Your reaction time: {milliseconds:F0} ms.", 5f);
                Finished?.Invoke();
            }
        }

        /// <summary>
        /// Registers this game mode when the game starts.
        /// </summary>
        [RuntimeInitializeOnLoadMethod]
        private static void RegisterOnLoad()
        {
            GameModeManager.Register(new ReactionTestGameMode());
        }
    }
}
